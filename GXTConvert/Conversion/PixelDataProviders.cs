using GXTConvert.FileFormat;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;

namespace GXTConvert.Conversion
{
    public static class PixelDataProviders
    {
        public static readonly Dictionary<SceGxmTextureFormat, PixelFormat> PixelFormatMap = new Dictionary<SceGxmTextureFormat, PixelFormat>();
        public static readonly Dictionary<SceGxmTextureFormat, ProviderFunctionDelegate> ProviderFunctions = new Dictionary<SceGxmTextureFormat, ProviderFunctionDelegate>();

        static PixelDataProviders()
        {
            InitializePixelFormatMap();
            InitializeProviderFunctions();
        }

        private static void InitializePixelFormatMap()
        {
            PixelFormatMap[SceGxmTextureFormat.U8_1RRR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8_R000] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8_R111] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8_RGGG] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8_00GR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U1U5U5U5_ARGB] = PixelFormat.Format16bppArgb1555;
            PixelFormatMap[SceGxmTextureFormat.U4U4U4U4_ARGB] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U5U6U5_RGB] = PixelFormat.Format16bppRgb565;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8U8_RGBA] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8U8_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8U8_ARGB] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8U8_BGRA] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.A8B8G8R8] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.UBC1_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.UBC2_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.UBC3_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRT2BPP_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRT2BPP_1BGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRT4BPP_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRT4BPP_1BGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRTII2BPP_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRTII2BPP_1BGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRTII4BPP_ABGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.PVRTII4BPP_1BGR] = PixelFormat.Format32bppArgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8_RGB] = PixelFormat.Format24bppRgb;
            PixelFormatMap[SceGxmTextureFormat.U8U8U8X8_RGB1] = PixelFormat.Format32bppRgb;
            PixelFormatMap[SceGxmTextureFormat.P4_ABGR] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_ARGB] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_RGBA] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_BGRA] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_1BGR] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_1RGB] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_RGB1] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P4_BGR1] = PixelFormat.Format4bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_ABGR] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_ARGB] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_RGBA] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_BGRA] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_1BGR] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_1RGB] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_RGB1] = PixelFormat.Format8bppIndexed;
            PixelFormatMap[SceGxmTextureFormat.P8_BGR1] = PixelFormat.Format8bppIndexed;
        }

        private static void InitializeProviderFunctions()
        {
            ProviderFunctions[SceGxmTextureFormat.U8_1RRR] = PixelProviderU8_1RRR;
            ProviderFunctions[SceGxmTextureFormat.U8_R000] = PixelProviderU8_R000;
            ProviderFunctions[SceGxmTextureFormat.U8_R111] = PixelProviderU8_R111;
            ProviderFunctions[SceGxmTextureFormat.U8U8_RGGG] = PixelProviderU8U8_RGGG;
            ProviderFunctions[SceGxmTextureFormat.U8U8_00GR] = PixelProviderU8U8_00GR;
            ProviderFunctions[SceGxmTextureFormat.U1U5U5U5_ARGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U4U4U4U4_ARGB] = PixelProviderU4U4U4U4_ARGB;
            ProviderFunctions[SceGxmTextureFormat.U5U6U5_RGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8U8_RGBA] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8U8_ABGR] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8U8_ARGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8U8_BGRA] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.A8B8G8R8] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.UBC1_ABGR] = PixelProviderDXTx;
            ProviderFunctions[SceGxmTextureFormat.UBC2_ABGR] = PixelProviderDXTx;
            ProviderFunctions[SceGxmTextureFormat.UBC3_ABGR] = PixelProviderDXTx;
            ProviderFunctions[SceGxmTextureFormat.PVRT2BPP_ABGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRT2BPP_1BGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRT4BPP_ABGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRT4BPP_1BGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRTII2BPP_ABGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRTII2BPP_1BGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRTII4BPP_ABGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.PVRTII4BPP_1BGR] = PixelProviderPVRTC;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8_RGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.U8U8U8X8_RGB1] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P4_ABGR] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_ARGB] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_RGBA] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_BGRA] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_1BGR] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_1RGB] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_RGB1] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P4_BGR1] = PixelProviderP4;
            ProviderFunctions[SceGxmTextureFormat.P8_ABGR] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_ARGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_RGBA] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_BGRA] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_1BGR] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_1RGB] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_RGB1] = PixelProviderDirect;
            ProviderFunctions[SceGxmTextureFormat.P8_BGR1] = PixelProviderDirect;
        }

        public delegate byte[] ProviderFunctionDelegate(BinaryReader reader, SceGxtTextureInfo info);

        private static byte[] PixelProviderDirect(BinaryReader reader, SceGxtTextureInfo info)
        {
            return reader.ReadBytes((int)info.DataSize);
        }

        private static byte[] PixelProviderDXTx(BinaryReader reader, SceGxtTextureInfo info)
        {
            return Compression.DXTx.Decompress(reader, info);
        }

        private static byte[] PixelProviderPVRTC(BinaryReader reader, SceGxtTextureInfo info)
        {
            return Compression.PVRTC.Decompress(reader, info);
        }

        private static byte[] PixelProviderP4(BinaryReader reader, SceGxtTextureInfo info)
        {
            byte[] pixelData = new byte[info.DataSize];
            for (int i = 0; i < pixelData.Length; i++)
            {
                byte idx = reader.ReadByte();
                pixelData[i] = (byte)(idx >> 4 | idx << 4);
            }
            return pixelData;
        }

        private static byte[] PixelProviderU8_1RRR(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCount = (int)info.DataSize;
            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                int destOffset = i * 4;
                byte value = reader.ReadByte();
                pixelData[destOffset + 0] = pixelData[destOffset + 1] = pixelData[destOffset + 2] = value;
                pixelData[destOffset + 3] = 0xFF;
            }
            return pixelData;
        }

        private static byte[] PixelProviderU8_R000(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCount = (int)info.DataSize;
            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                int destOffset = i * 4;
                pixelData[destOffset + 0] = pixelData[destOffset + 1] = pixelData[destOffset + 2] = 0x00;
                pixelData[destOffset + 3] = reader.ReadByte();
            }
            return pixelData;
        }

        private static byte[] PixelProviderU8_R111(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCount = (int)info.DataSize;
            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                int destOffset = i * 4;
                pixelData[destOffset + 0] = pixelData[destOffset + 1] = pixelData[destOffset + 2] = 0xFF;
                pixelData[destOffset + 3] = reader.ReadByte();
            }
            return pixelData;
        }

        private static byte[] PixelProviderU8U8_RGGG(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCount = (int)info.DataSize / 2;
            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                int destOffset = i * 4;
                pixelData[destOffset + 3] = reader.ReadByte(); // A
                byte value = reader.ReadByte(); // L
                pixelData[destOffset + 0] = pixelData[destOffset + 1] = pixelData[destOffset + 2] = value;
            }
            return pixelData;
        }

        private static byte[] PixelProviderU8U8_00GR(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCount = (int)info.DataSize / 2;
            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                int destOffset = i * 4;
                pixelData[destOffset + 1] = reader.ReadByte(); // G
                pixelData[destOffset + 2] = reader.ReadByte(); // R
                pixelData[destOffset + 0] = pixelData[destOffset + 3] = 0x00;
            }
            return pixelData;
        }

        private static byte[] PixelProviderU4U4U4U4_ARGB(BinaryReader reader, SceGxtTextureInfo info)
        {
            int pixelCountFromDataSize = (int)info.DataSize / 2;

            int pixelCountFromDimensions = info.GetWidthRounded() * info.GetHeightRounded();

            int pixelCount = Math.Min(pixelCountFromDataSize, pixelCountFromDimensions);

            byte[] pixelData = new byte[pixelCount * 4];

            for (int i = 0; i < pixelCount; i++)
            {
                ushort rgba = reader.ReadUInt16();
                int destOffset = i * 4;

                pixelData[destOffset + 3] = (byte)(((rgba >> 12) & 0xF) * 17); // A
                pixelData[destOffset + 0] = (byte)(((rgba >> 8) & 0xF) * 17);  // R
                pixelData[destOffset + 1] = (byte)(((rgba >> 4) & 0xF) * 17);  // G
                pixelData[destOffset + 2] = (byte)((rgba & 0xF) * 17);         // B
            }

            return pixelData;
        }
    }
}
