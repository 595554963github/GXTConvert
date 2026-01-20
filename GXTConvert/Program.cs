using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;

using GXTConvert.Exceptions;
using GXTConvert.FileFormat;
using GXTConvert.FileFormat.BUV;

namespace GXTConvert
{
    class Program
    {
        static char[] directorySeparators = new char[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
        static int indent = 0, baseIndent = 0;
        static bool keepFiles = false;
        static DirectoryInfo globalOutputDir = null;

        static void Main(string[] args)
        {
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();

            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                var name = (assembly.GetCustomAttributes(typeof(AssemblyProductAttribute), false).FirstOrDefault() as AssemblyProductAttribute).Product;
                var version = new Version((assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false).FirstOrDefault() as AssemblyFileVersionAttribute).Version);
                var description = (assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false).FirstOrDefault() as AssemblyDescriptionAttribute).Description;
                var copyright = (assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false).FirstOrDefault() as AssemblyCopyrightAttribute).Copyright;

                IndentWriteLine("------------------------------------------------------------------");
                IndentWriteLine("{0} v{1}.{2} - {3}", name, version.Major, version.Minor, description);
                IndentWriteLine("{0}", copyright);
                IndentWriteLine("------------------------------------------------------------------");
                IndentWriteLine("PVRTC解压缩代码由Imagination Technologies Ltd.提供");
                IndentWriteLine("感谢@FireyFly和@Ehm2k!");
                IndentWriteLine("------------------------------------------------------------------");
                IndentWriteLine();

                args = CommandLineTools.CreateArgs(Environment.CommandLine);

                if (args.Length < 2)
                    throw new CommandLineArgsException("<输入路径 ...> [--keep | --output <目录>]");

                List<DirectoryInfo> inputDirs = new List<DirectoryInfo>();
                List<FileInfo> inputFiles = new List<FileInfo>();

                for (int i = 1; i < args.Length; i++)
                {
                    DirectoryInfo directory = new DirectoryInfo(args[i]);
                    if (directory.Exists)
                    {
                        IEnumerable<FileInfo> files = directory.EnumerateFiles("*", SearchOption.AllDirectories).Where(x => x.Extension != ".png");
                        IndentWriteLine("添加目录'{0}',找到{1}个文件...", directory.Name, files.Count());
                        inputDirs.Add(directory);
                        continue;
                    }

                    FileInfo file = new FileInfo(args[i]);
                    if (file.Exists)
                    {
                        IndentWriteLine("添加文件'{0}'...", file.Name);
                        inputFiles.Add(file);
                        continue;
                    }

                    if (args[i].StartsWith("-"))
                    {
                        switch (args[i].TrimStart('-'))
                        {
                            case "k":
                            case "keep":
                                keepFiles = true;
                                IndentWriteLine("已启用保留已存在文件模式");
                                break;

                            case "o":
                            case "output":
                                globalOutputDir = new DirectoryInfo(args[++i]);
                                IndentWriteLine("设置输出目录为:{0}", globalOutputDir.FullName);
                                break;

                            default:
                                IndentWriteLine("未知参数'{0}'", args[i]);
                                break;
                        }
                        continue;
                    }

                    IndentWriteLine("文件或目录'{0}'未找到", args[i]);
                }

                if (inputDirs.Count > 0)
                {
                    foreach (DirectoryInfo inputDir in inputDirs)
                    {
                        IndentWriteLine();
                        IndentWriteLine("解析目录 '{0}'...", inputDir.Name);
                        baseIndent = indent++;

                        DirectoryInfo outputDir = (globalOutputDir != null ? globalOutputDir : inputDir);
                        foreach (FileInfo inputFile in inputDir.EnumerateFiles("*", SearchOption.AllDirectories).Where(x => x.Extension != ".png" && !IsSubdirectory(x.Directory, outputDir)))
                            ProcessInputFile(inputFile, inputDir, outputDir);

                        indent--;
                    }
                }

                if (inputFiles.Count > 0)
                {
                    IndentWriteLine();
                    IndentWriteLine("解析文件...");
                    baseIndent = indent++;

                    foreach (FileInfo inputFile in inputFiles)
                    {
                        DirectoryInfo outputDir = (globalOutputDir != null ? globalOutputDir : inputFile.Directory);
                        ProcessInputFile(inputFile, inputFile.Directory, outputDir);
                    }
                }
            }
#if !DEBUG
            catch (CommandLineArgsException claEx)
            {
                IndentWriteLine("参数无效;期望格式:{0}", claEx.ExpectedArgs);
            }
            catch (Exception ex)
            {
                IndentWriteLine("发生异常:{0}", ex.Message);
            }
#endif
            finally
            {
                stopwatch.Stop();

                indent = baseIndent = 0;

                IndentWriteLine();
                IndentWriteLine("操作完成,用时:{0}", GetReadableTimespan(stopwatch.Elapsed));
                IndentWriteLine();
                IndentWriteLine("按任意键退出");
                Console.ReadKey();
            }
        }

        private static void ProcessInputFile(FileInfo inputFile, DirectoryInfo inputDir, DirectoryInfo outputDir)
        {
            try
            {
                if (!outputDir.Exists) Directory.CreateDirectory(outputDir.FullName);

                string displayPath = inputFile.FullName.Replace(inputDir.FullName, string.Empty).TrimStart(directorySeparators);
                IndentWriteLine("文件 '{0}'... ", displayPath);
                baseIndent = indent++;

                string relativeDirectory = inputFile.DirectoryName.TrimEnd(directorySeparators).Replace(inputDir.FullName.TrimEnd(directorySeparators), string.Empty).TrimStart(directorySeparators);

                if (keepFiles)
                {
                    string existenceCheckPath = Path.Combine(outputDir.FullName, relativeDirectory);
                    string existenceCheckPattern = Path.GetFileNameWithoutExtension(inputFile.Name) + "*";
                    if (Directory.Exists(existenceCheckPath) && Directory.EnumerateFiles(existenceCheckPath, existenceCheckPattern).Any())
                    {
                        IndentWriteLine("文件已存在,跳过");
                        return;
                    }
                }

                using (FileStream fileStream = new FileStream(inputFile.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    GxtBinary gxtInstance = new GxtBinary(fileStream);

                    for (int i = 0; i < gxtInstance.TextureInfos.Length; i++)
                    {
                        string outputFilename = string.Format("{0}.png", Path.GetFileNameWithoutExtension(inputFile.Name));
                        if (gxtInstance.TextureInfos.Length > 1)
                        {
                            outputFilename = string.Format("{0}_{1}.png", Path.GetFileNameWithoutExtension(inputFile.Name), i + 1);
                        }
                        FileInfo outputFile = new FileInfo(Path.Combine(outputDir.FullName, relativeDirectory, outputFilename));

                        SceGxtTextureInfo info = gxtInstance.TextureInfos[i];

                        IndentWriteLine("纹理 #{0}: {1}x{2} ({3}, {4})", (i + 1), info.GetWidth(), info.GetHeight(), info.GetTextureFormat(), info.GetTextureType());
                        indent++;

                        if (!outputFile.Directory.Exists) Directory.CreateDirectory(outputFile.Directory.FullName);
                        gxtInstance.Textures[i].Save(outputFile.FullName, System.Drawing.Imaging.ImageFormat.Png);
                        IndentWriteLine("已保存: {0}", outputFile.Name);

                        indent--;
                    }

                    if (gxtInstance.BUVChunk != null)
                    {
                        indent++;
                        for (int i = 0; i < gxtInstance.BUVTextures.Length; i++)
                        {
                            string outputFilename = string.Format("{0}_buv_{1}.png", Path.GetFileNameWithoutExtension(inputFile.Name), i + 1);
                            FileInfo outputFile = new FileInfo(Path.Combine(outputDir.FullName, relativeDirectory, outputFilename));

                            BUVEntry entry = gxtInstance.BUVChunk.Entries[i];

                            IndentWriteLine("BUV块 #{0}: {1}x{2} (起点 X:{3}, Y:{4})", (i + 1), entry.Width, entry.Height, entry.X, entry.Y);
                            indent++;

                            if (!outputFile.Directory.Exists) Directory.CreateDirectory(outputFile.Directory.FullName);
                            gxtInstance.BUVTextures[i].Save(outputFile.FullName, System.Drawing.Imaging.ImageFormat.Png);
                            IndentWriteLine("已保存:{0}", outputFile.Name);

                            indent--;
                        }
                        indent--;
                    }
                }
            }
#if !DEBUG
            catch (VersionNotImplementedException vniEx)
            {
                IndentWriteLine("GXT版本{0:D2} (0x{1:X8})不支持", (vniEx.Version & 0xFFFF), vniEx.Version);
            }
            catch (FormatNotImplementedException fniEx)
            {
                IndentWriteLine("格式'{0}'不支持", fniEx.Format);
            }
            catch (PaletteNotImplementedException pniEx)
            {
                IndentWriteLine("调色板格式'{0}'不支持", pniEx.Format);
            }
            catch (TypeNotImplementedException tniEx)
            {
                IndentWriteLine("类型'{0}'不支持", tniEx.Type);
            }
            catch (UnknownMagicException umEx)
            {
                IndentWriteLine("未知魔术数字:{0}", umEx.Message);
            }
            catch (Exception ex)
            {
                IndentWriteLine("处理异常:{0}", ex.Message);
            }
#endif
            finally
            {
                indent = baseIndent;
            }
        }

        private static void IndentWriteLine(string format = "", params object[] param)
        {
            Console.WriteLine(format.Insert(0, new string(' ', indent)), param);
        }

        private static string GetReadableTimespan(TimeSpan span)
        {
            string formatted = string.Format("{0}{1}{2}{3}{4}",
            span.Duration().Days > 0 ? string.Format("{0:0}天{1}, ", span.Days, span.Days == 1 ? "" : "") : "",
            span.Duration().Hours > 0 ? string.Format("{0:0}小时{1}, ", span.Hours, span.Hours == 1 ? "" : "") : "",
            span.Duration().Minutes > 0 ? string.Format("{0:0}分钟{1}, ", span.Minutes, span.Minutes == 1 ? "" : "") : "",
            span.Duration().Seconds > 0 ? string.Format("{0:0}秒{1}, ", span.Seconds, span.Seconds == 1 ? "" : "") : "",
            span.Duration().Milliseconds > 0 ? string.Format("{0:0}毫秒{1}", span.Milliseconds, span.Milliseconds == 1 ? "" : "") : "");
            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);
            if (string.IsNullOrEmpty(formatted)) formatted = "0秒";
            return formatted;
        }

        private static bool IsSubdirectory(DirectoryInfo childDir, DirectoryInfo parentDir)
        {
            if (parentDir.FullName == childDir.FullName) return true;

            DirectoryInfo child = childDir.Parent;
            while (child != null)
            {
                if (child.FullName == parentDir.FullName) return true;
                child = child.Parent;
            }

            return false;
        }
    }
}