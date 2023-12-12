namespace Light.Easy.Epos.BusinessLogic.Xml.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using ICSharpCode.SharpZipLib.GZip;

    public static class XDocumentExtensions
    {
        private static sbyte[] DECODABET = new sbyte[]
        {
                -9, -9, -9, -9, -9, -9, -9, -9, -9, -5,
                -5, -9, -9, -5, -9, -9, -9, -9, -9, -9,
                -9, -9, -9, -9, -9, -9, -9, -9, -9, -9,
                -9, -9, -5, -9, -9, -9, -9, -9, -9, -9,
                -9, -9, -9, 62, -9, -9, -9, 63, 52, 53,
                54, 55, 56, 57, 58, 59, 60, 61, -9, -9,
                -9, -1, -9, -9, -9, 0, 1, 2, 3, 4,
                5, 6, 7, 8, 9, 10, 11, 12, 13, 14,
                15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
                25, -9, -9, -9, -9, -9, -9, 26, 27, 28,
                29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
                39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
                49, 50, 51, -9, -9, -9, -9
        };

        public static string GetResponseIdFromDocument(this XDocument doc)
        {
            string respId = doc.XPathSelectElement($"//*/*[@responseId]")?.Attribute("responseId").Value;
            if (respId == null)
            {
                respId = doc.XPathSelectElement($"//*/*[@ResponseId]")?.Attribute("ResponseId").Value;
            }

            return respId;
        }

        public static bool HasError(this XDocument doc)
        {
            bool hasError = doc.XPathSelectElement($"//*/Validierungsfehler") != null;
            if (!hasError)
            {
                hasError = doc.XPathSelectElement($"//*/error") != null;
            }

            return hasError;
        }

        public static string GetOrderIdFromDocument(this XDocument doc)
        {
            string orderId = doc.XPathSelectElement($"//*/orderId")?.Value;
            if (orderId == null)
            {
                orderId = doc.XPathSelectElement($"//*/AuftragsId")?.Value;
            }

            return orderId;
        }

        public static List<XDocument> ChunkDocument(this XDocument doc)
        {
            var newResponses = new List<XDocument>();

            var childs = doc.Root.Elements().ToArray(); // split into elements

            foreach (var child in childs)
            {
                var newDoc = new XDocument(new XElement(doc.Root.Name.LocalName, child));

                newResponses.Add(newDoc);
            }

            return newResponses;
        }

        public static byte[] ExtractPdfFromXmlResponse(this XDocument doc)
        {
            var elements = doc.XPathSelectElements($"//*/file/content");

            if (!elements.Any())
            {
                elements = doc.XPathSelectElements($"//*/Datei/Inhalt");
            }

            StringBuilder sb = new StringBuilder();

            foreach (var part in elements)
            {
                sb.Append(part.Value);
            }

            if (sb.Length > 0)
            {
                elements.First().Parent.Remove(); // remove the <file or <Datei element as we need to return this to parser

                byte[] bytes = expandBase64FileToByteArray(sb.ToString());

                return bytes;
            }

            return null;
        }

        #region PdfExtraction

        // getted from the java code translated to C# 16.12.2021 KP
        public static byte[] decode(string paramString)
        {
            byte[] arrayOfByte;
            arrayOfByte = Encoding.UTF8.GetBytes(paramString);

            arrayOfByte = decode(arrayOfByte, 0, arrayOfByte.Length);

            if (arrayOfByte != null && arrayOfByte.Length >= 4)
            {
                int i = arrayOfByte[0] & 0xFF | arrayOfByte[1] << 8 & 0xFF00;
                if (35615 == i)
                {
                    MemoryStream byteArrayInputStream = null;
                    GZipInputStream gZIPInputStream = null;
                    MemoryStream byteArrayOutputStream = null;
                    byte[] arrayOfByte1 = new byte[2048];

                    try
                    {
                        byteArrayOutputStream = new MemoryStream();
                        byteArrayInputStream = new MemoryStream(arrayOfByte);
                        gZIPInputStream = new GZipInputStream(byteArrayInputStream);

                        int j;
                        while ((j = gZIPInputStream.Read(arrayOfByte1)) > 0)
                        {
                            byteArrayOutputStream.Write(arrayOfByte1, 0, j);
                        }

                        arrayOfByte = byteArrayOutputStream.ToArray();
                    }
                    catch (IOException iOException)
                    {
                        Console.WriteLine(iOException);
                    }
                    finally
                    {
                        try
                        {
                            byteArrayOutputStream.Close();
                        }
                        catch
                        {
                            throw;
                        }
                        try
                        {
                            gZIPInputStream.Close();
                        }
                        catch
                        {
                            throw;
                        }
                        try
                        {
                            byteArrayInputStream.Close();
                        }
                        catch
                        {
                            throw;
                        }
                    }
                }
            }

            return arrayOfByte;
        }

        public static byte[] decode(byte[] paramArrayOfbyte, int paramInt1, int paramInt2)
        {
            int i = paramInt2 * 3 / 4;
            sbyte[] arrayOfByte1 = new sbyte[i];
            int j = 0;
            sbyte[] arrayOfByte2 = new sbyte[4];
            byte b = 0;
            int k = 0;
            sbyte b1 = 0;
            sbyte b2 = 0;
            for (k = paramInt1; k < paramInt1 + paramInt2; k++)
            {
                b1 = (sbyte)(paramArrayOfbyte[k] & sbyte.MaxValue);
                b2 = DECODABET[b1];
                if (b2 >= -5)
                {
                    if (b2 >= -1)
                    {
                        arrayOfByte2[b++] = b1;
                        if (b > 3)
                        {
                            j += decode4to3(arrayOfByte2, 0, arrayOfByte1, j);
                            b = 0;
                            if (b1 == 61)
                            {
                                break;
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("badInput", k + string.Empty, paramArrayOfbyte[k] + string.Empty);
                    return null;
                }
            }

            byte[] arrayOfByte3 = new byte[j];
            Array.Copy(arrayOfByte1, 0, arrayOfByte3, 0, j);
            return arrayOfByte3;
        }

        private static int decode4to3(sbyte[] paramArrayOfbyte1, int paramInt1, sbyte[] paramArrayOfbyte2, int paramInt2)
        {
            if (paramArrayOfbyte1[paramInt1 + 2] == 61)
            {
                int i = (DECODABET[paramArrayOfbyte1[paramInt1]] & 0xFF) << 18 | (DECODABET[paramArrayOfbyte1[paramInt1 + 1]] & 0xFF) << 12;
                paramArrayOfbyte2[paramInt2] = (sbyte)(i >> 16);
                return 1;
            }

            if (paramArrayOfbyte1[paramInt1 + 3] == 61)
            {
                int i = (DECODABET[paramArrayOfbyte1[paramInt1]] & 0xFF) << 18 | (DECODABET[paramArrayOfbyte1[paramInt1 + 1]] & 0xFF) << 12 | (DECODABET[paramArrayOfbyte1[paramInt1 + 2]] & 0xFF) << 6;
                paramArrayOfbyte2[paramInt2] = (sbyte)(i >> 16);
                paramArrayOfbyte2[paramInt2 + 1] = (sbyte)(i >> 8);
                return 2;
            }

            try
            {
                int i = (DECODABET[paramArrayOfbyte1[paramInt1]] & 0xFF) << 18 | (DECODABET[paramArrayOfbyte1[paramInt1 + 1]] & 0xFF) << 12 | (DECODABET[paramArrayOfbyte1[paramInt1 + 2]] & 0xFF) << 6 | DECODABET[paramArrayOfbyte1[paramInt1 + 3]] & 0xFF;
                paramArrayOfbyte2[paramInt2] = (sbyte)(i >> 16);
                paramArrayOfbyte2[paramInt2 + 1] = (sbyte)(i >> 8);
                paramArrayOfbyte2[paramInt2 + 2] = (sbyte)i;
                return 3;
            }
            catch (Exception runtimeException)
            {
                Console.WriteLine("internalError", new object[] { paramArrayOfbyte1[paramInt1] + string.Empty, DECODABET[paramArrayOfbyte1[paramInt1]] + string.Empty, paramArrayOfbyte1[paramInt1 + 1] + string.Empty, DECODABET[paramArrayOfbyte1[paramInt1 + 1]] + string.Empty, paramArrayOfbyte1[paramInt1 + 2] + string.Empty, DECODABET[paramArrayOfbyte1[paramInt1 + 2]] + string.Empty, paramArrayOfbyte1[paramInt1 + 3] + string.Empty, DECODABET[paramArrayOfbyte1[paramInt1 + 3]] + string.Empty }, runtimeException);
                return -1;
            }
        }

        public static byte[] expandBase64FileToByteArray(string paramString)
        {
            return (paramString == null || paramString.Trim().Length == 0) ? null : decode(concatSplitFile(paramString.Trim('\n').Trim()));
        }

        private static string concatSplitFile(string paramString)
        {
            try
            {
                StringBuilder sb = null;
                if (isCompressedBase64File(paramString))
                {
                    sb = new StringBuilder();
                    string[] arrayOfString = paramString.Split("<[//]{0,1}part>");
                    for (byte b = 1; b < arrayOfString.Length - 1; b++)
                    {
                        sb.Append(arrayOfString[b]);
                    }

                    return sb.ToString();
                }

                return paramString;
            }
            catch (Exception exception)
            {
                throw new Exception("ENCRYPTION_ERROR", exception);
            }
        }

        public static bool isCompressedBase64File(string paramString)
        {
            return paramString != null && paramString.IndexOf("<file>") == 0 && paramString.IndexOf("</file>") > 0;
        }

        #endregion
    }
}
