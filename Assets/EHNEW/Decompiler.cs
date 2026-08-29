using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
//using GameDatabase.Storage;
using Ionic.Zlib;
using System.Text;
using CommonComponents.Serialization;

namespace EHNEW
{
    public class Decompiler : MonoBehaviour
    {
        private void Start()
        {
            Decompile(Application.dataPath + "/../Mods/Defragmented space", Application.dataPath + "/../Decompiled");
        }
        private void Decompile(string modPath, string decompileTo)
        {
            bool containsHeader = false;
            using var file = EncryptionRemover.RemoveEncryption(modPath, ref containsHeader);
            var zlibStream = new ZlibStream(file, CompressionMode.Decompress);
            var content = zlibStream;
            if (containsHeader)
            {
                content.ReadInt32();
                content.ReadString();
                content.ReadString();
                content.ReadInt32();
                content.ReadInt32();
            }
            else
            {
                content.ReadString();
                content.ReadString();
            }        
            //Debug.LogError("11111111111111111111111111111111: " + Name);
            var itemCount = 0;
            Directory.CreateDirectory(decompileTo + @"\Jsons");
            Directory.CreateDirectory(decompileTo + @"\Sprites");
            Directory.CreateDirectory(decompileTo + @"\localization");
            Directory.CreateDirectory(decompileTo + @"\WavAudioClip");
            Directory.CreateDirectory(decompileTo + @"\OggAudioClip");
            while (true)
            {
                
                var type = content.ReadByte();
                if (type == -1) // end of file
                {
                    break;
                }
                else if (type == 1) // json
                {
                    
                    var fileContent = content.ReadString();
                    CreateJsonFile(fileContent,itemCount.ToString() + ".json",decompileTo + @"\Jsons");
                    itemCount++;
                }
                else if (type == 2) // image
                {
                    var nameImg = content.ReadString();
                    var image = content.ReadByteArray();
                    //Debug.Log(image.Length);
                    CreateFile(image, nameImg + ".png",  decompileTo + @"\Sprites");
                    
                }
                else if (type == 3) // localization
                {
                    var nameLocalization = content.ReadString();
                    var text = content.ReadString();
                    CreateLocalization(text, nameLocalization + ".xml",decompileTo + @"\localization");
                    
                }
                else if (type == 4) // wav audioClip
                {
                    var nameWav = content.ReadString();
                    var audioClip = content.ReadByteArray();
                    CreateFile(audioClip, nameWav + ".wav", decompileTo + @"\WavAudioClip");
                    
                }
                else if (type == 5) // ogg audioClip
                {
                    var nameOgg = content.ReadString();
                    var audioClip = content.ReadByteArray();
                    CreateFile(audioClip, nameOgg + ".ogg", decompileTo + @"\OggAudioClip");
                    
                }
            }

            if (itemCount == 0)
                throw new FileNotFoundException("Invalid database - ");
        }
    private void CreateFile(byte[] img,string name, string path)
    {
        FileStream debug = File.Create(path + @"\" + name );
        debug.Write(img);
        debug.Flush();
    }
    private void CreateJsonFile(string content,string name, string path)
    {
                FileStream debug = File.Create(path + @"\" + name );
        debug.Write(Encoding.Default.GetBytes(content));
        debug.Flush();
    }
    private void CreateLocalization(string content, string name, string path)
    {
        FileStream debug = File.Create(path + @"\" + name );
        debug.Write(Encoding.Default.GetBytes(content));
        debug.Flush();
    }
    }


public static class EncryptionRemover
{
    public static Stream RemoveEncryption(string modPath, ref bool containsHeader)
    {
        //FileStream debug = File.Create(saveTo);
        var fileE = File.ReadAllBytes(modPath);


        var fileEA =  RemoveLastByte(fileE);//fileE;
        UnityEngine.Debug.Log(fileEA.Length);
        byte[] fileU = null;
        if (ContainsHeader(fileE))
        {
            fileU = RemoveHeader(fileEA);
            containsHeader = true;
        }
        else
        {
            fileU = fileEA;
            containsHeader = false;
        }

        UnityEngine.Debug.Log(fileU.Length);
        var fileB = new byte[fileU.Length];
        uint num2 = 0x12345678 ^ (uint)fileU.Length;
		uint num3 = 0x87654321 ^ (uint)fileU.Length;
        
        for (int i = 0; i < fileU.Length; i++)
        {
            fileB[i] = (byte)(fileU[i] ^ (byte)random(ref num2, ref num3));
        }
        //from time to time might throw an error
        //var serializedData = ZlibStream.UncompressBuffer(fileB);//ZlibStream.UncompressBuffer(fileB);UncompressString(fileB);
        return new MemoryStream(fileB);
    }
    
    		private static uint random(ref uint w, ref uint z)
		{
			z = 36969U * (z & 65535U) + (z >> 16);
			w = 18000U * (w & 65535U) + (w >> 16);

			return (z << 16) + w;
		}
    public static byte[] RemoveHeader(byte[] fileE)
    {
        var output = new byte[fileE.Length - 4];
        for (int i = 4; i < fileE.Length; i++)
            output[i - 4] = fileE[i];

        return output;
    }
    private static bool ContainsHeader(byte[] fileEA)
    {
        byte[] header = new byte[]{94, 186, 122, 218};
        int checkSum = 0;
        for (int i = 0; i < 4; i++)
            if (fileEA[i] == header[i])
                checkSum++;

        if (checkSum == 0)
            return false;
        else
            return true;
    }
    private static byte[] RemoveHeader()
    {
        return null;
    }
    private static byte[] RemoveLastByte(byte[] fileE)
    {
        var fileEA = new byte[fileE.Length - 1];
        //List<byte> fileEList = fileE.OfType<byte>().ToList();
        for (int i = 0; i < fileEA.Length; i++)
        {    fileEA[i] = fileE[i];
        }
        return fileEA;
    }
}
}