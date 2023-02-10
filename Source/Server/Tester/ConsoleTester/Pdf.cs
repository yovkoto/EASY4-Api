namespace ConsoleTester
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Linq;
    using iTextSharp.text;
    using iTextSharp.text.pdf.parser;
    using iTextSharp.text.pdf;

    public class Pdf
    {
        public void Run()
        {
            //https://stackoverflow.com/questions/23909893/getting-coordinates-of-string-using-itextextractionstrategy-and-locationtextextr

            //Our test file
            var testFile = "d:\\sex.pdf";
            var dest = "d:\\sex-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

            //Create an instance of our strategy
            var t = new MyLocationTextExtractionStrategy("#Customer");

            using (var doc = new PdfDocument())
            {
                
            }


                //Parse page 1 of the document above
                using (var r = new PdfReader(testFile))
                {
                    var ex = PdfTextExtractor.GetTextFromPage(r, 3, t);

                    //Loop through each chunk found
                    foreach (var p in t.myPoints)
                    {
                        Console.WriteLine(string.Format("Found text {0} at {1}x{2}", p.Text, p.Rect.Left, p.Rect.Bottom));

                        var mem = new MemoryStream();
                        PdfStamper stamper = new PdfStamper(r, mem);
                        Image image = Image.GetInstance("d:\\sex.jpg");
                        image.SetAbsolutePosition(p.Rect.Left, p.Rect.Bottom);
                    image.ScaleAbsolute(200, 80);
                        PdfContentByte over = stamper.GetOverContent(3);
                        over.AddImage(image);
                        stamper.Close();

                        var ba = mem.ToArray();

                    System.IO.File.WriteAllBytes(dest, ba);
                    }
                }
            
        }

        //public void Runxx()
        //{

        //    StringBuilder text = new StringBuilder();
        //    using (var doc = new PdfDocument(new PdfReader(@"d:\\sex.pdf"), new PdfWriter(@"d:\\sex-image.pdf")))
        //    {
        //        //PdfReader pdfReader = new PdfReader(fileName);
        //        for (int page = 1; page <= doc.GetNumberOfPages(); page++)
        //        {

        //            iText.Kernel.Pdf.Canvas.Parser.PdfDocumentContentParser
        //            ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
        //            string currentText = PdfTextExtractor.GetTextFromPage(doc.GetReader(), page, strategy);
        //            currentText = Encoding.UTF8.GetString(ASCIIEncoding.Convert(
        //                Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(currentText)));
        //            text.Append(currentText);
        //        }
        //    }


        //    //Open PDF document
        //    using (var doc = new PdfDocument(new PdfReader(@"d:\\sex.pdf"), new PdfWriter(@"d:\\sex-image.pdf")))
        //    {
        //        //var pc = doc.GetNumberOfPages();
        //        //Enumerate pages
        //        //for(int i = 0; i < pc; i++)
        //        //{
        //        //var page = doc.GetPage(i);

        //        var oc = doc.GetNumberOfPdfObjects();

        //        for (int j = 0; j < oc; j++)
        //        {
        //            var o = doc.GetPdfObject(j);

        //            if (o != null && o is PdfStream)
        //            {
        //                byte[] b;
        //                try
        //                {

        //                    // Get decoded stream bytes.
        //                    b = ((PdfStream)o).GetBytes();



        //                }
        //                catch (PdfException exc)
        //                {

        //                    // Get originally encoded stream bytes
        //                    b = ((PdfStream)o).GetBytes(false);
        //                }
        //                var s = System.Text.Encoding.ASCII.GetString(b);

        //                if (s.Contains("Customer"))
        //                {
        //                    System.Diagnostics.Trace.WriteLine("s: " + s);

        //                    Document document = new Document(doc);

        //                    // Load image from disk
        //                    ImageData imageData = ImageDataFactory.Create("d:\\sex.jpg");
        //                    // Create layout image object and provide parameters. Page number = 1
        //                    Image image = new Image(imageData).ScaleAbsolute(100, 200).SetFixedPosition(1, 25, 25);
        //                    // This adds the image to the page
        //                    document.Add(image);

        //                    document.Close();

        //                    return;
        //                }
        //            }
        //        }

        //        //var found = page.Text.Find("text for search", FindFlags.MatchWholeWord, 0);
        //        //if (found == null)
        //        //    return; //nothing found
        //        //do
        //        //{
        //        //    var textInfo = found.FindedText;
        //        //    foreach (var rect in textInfo.Rects)
        //        //    {
        //        //        float x = rect.left;
        //        //        float y = rect.top;
        //        //        //...
        //        //    }
        //        //} while (found.FindNext());

        //        //page.Dispose();
        //        //}
        //    }
        //}

        //public void RunPDFS()
        //{
        //    PdfDocument pdf = PdfReader.Open(@"D:\sex.pdf", PdfDocumentOpenMode.Import);
        //    string s = "";

        //    foreach (var p in pdf.Pages)
        //    {
        //        Console.WriteLine("page ");

        //        foreach (var e in p.Elements)
        //        {
        //            this.Trace(e, 0);
        //            //Console.WriteLine("el " + e.Key);
        //        }

        //        //var e = searchPDFPage(ContentReader.ReadContent(p), "Customer");

        //        //if (e != null)
        //        //{
        //        //    Console.WriteLine("A");
        //        //    // match found.
        //        //}

        //        /*
        //        for (int index = 0; index < p.Contents.Elements.Count; index++)
        //        {
        //            var all = p.Contents.Elements.GetArray(index);

        //            foreach (var a in all)
        //            {
        //                System.Diagnostics.Trace.WriteLine("e: " + a);
        //                //(new PDFParser()).ExtractTextFromPDFBytes(x);
        //            }

        //            if (false)
        //            {
        //                // Get an XGraphics object for drawing
        //                XGraphics gfx = XGraphics.FromPdfPage(p);
        //                XImage image = XImage.FromFile("d:\\sex.jpg");
        //                gfx.DrawImage(image, 0, 0, 100, 100);

        //                // Save and start View
        //                pdf.Save("d:\\sex-2022.pdf");

        //                return;
        //            }

        //            //PdfDictionary.PdfStream stream = p.Contents.Elements.GetDictionary(index).Stream;
        //            //s += new PDFParser().ExtractTextFromPDFBytes(stream.Value);
        //        }
        //        */

        //        //foreach (var e in p.Elements)
        //        //{
        //        //    this.Trace(e, 0);
        //        //    //Console.WriteLine("el " + e.Key);
        //        //}
        //    }
        //}

        //public void Trace(object o, int level)
        //{
        //    if (o is PdfItem)
        //    {
        //        var i = o as PdfItem;
        //        Console.WriteLine(new string('=', level + 1) + "=>" + i);
        //    }
        //    else if (o is PdfArray)
        //    {
        //        var i = o as PdfItem;
        //        Console.WriteLine(new string('=', level + 1) + "=>" + i);
        //    }
        //    else if (o is KeyValuePair<string, PdfItem>)
        //    {
        //        var i = (KeyValuePair<string, PdfItem>) o;
        //        Console.WriteLine(new string('=', level + 1) + "=>" + i.Value);

        //        //var el = (PdfSharpCore.Pdf.PdfArray.ArrayElements) i.Value;

        //        if (i.Value is PdfReference)
        //        {
        //            var r = i.Value as PdfReference;

        //            //var oi = r.Value as PdfObjectInternals;


        //        }
        //    }
        //}

        //private object searchPDFPage(CObject cObject, string searchText)
        //{
        //    if (cObject is COperator cOperator)
        //    {
        //        if (cOperator.OpCode.Name == OpCodeName.Tj.ToString() ||
        //            cOperator.OpCode.Name == OpCodeName.TJ.ToString())
        //        {
        //            foreach (var cOperand in cOperator.Operands)
        //            {
        //                if (searchPDFPage(cOperand, searchText) != null)
        //                {
        //                    return cOperand;
        //                }
        //            }
        //        }
        //    }
        //    else if (cObject is CSequence cSequence)
        //    {
        //        foreach (var element in cSequence)
        //        {
        //            System.Diagnostics.Trace.WriteLine("->" + element);
        //            if (searchPDFPage(element, searchText) != null)
        //            {
        //                return element;
        //            }
        //        }
        //    }
        //    else if (cObject is CString cString)
        //    {
        //        System.Diagnostics.Trace.WriteLine("string: " + cString);

        //        if (cString.Value.Contains(searchText))
        //        {
        //            return cObject;
        //        }
        //        //{
        //        //    if (cString.Value.Substring(2) == searchText)
        //        //    {
        //        //        return true;
        //        //    }
        //        //}
        //    }
        //    return null;
        //}
    }

    //Helper class that stores our rectangle and text
    public class RectAndText
    {
        public Rectangle Rect;
        public String Text;
        public RectAndText(Rectangle rect, String text)
        {
            this.Rect = rect;
            this.Text = text;
        }
    }

    public class MyLocationTextExtractionStrategy : LocationTextExtractionStrategy
    {
        //Hold each coordinate
        public List<RectAndText> myPoints = new List<RectAndText>();

        //The string that we're searching for
        public String TextToSearchFor { get; set; }

        //How to compare strings
        public System.Globalization.CompareOptions CompareOptions { get; set; }

        public MyLocationTextExtractionStrategy(String textToSearchFor, System.Globalization.CompareOptions compareOptions = System.Globalization.CompareOptions.None)
        {
            this.TextToSearchFor = textToSearchFor;
            this.CompareOptions = compareOptions;
        }

        //Automatically called for each chunk of text in the PDF
        public override void RenderText(TextRenderInfo renderInfo)
        {
            base.RenderText(renderInfo);

            //See if the current chunk contains the text
            var startPosition = System.Globalization.CultureInfo.CurrentCulture.CompareInfo.IndexOf(renderInfo.GetText(), this.TextToSearchFor, this.CompareOptions);

            //If not found bail
            if (startPosition < 0)
            {
                return;
            }

            //Grab the individual characters
            var chars = renderInfo.GetCharacterRenderInfos().Skip(startPosition).Take(this.TextToSearchFor.Length).ToList();

            //Grab the first and last character
            var firstChar = chars.First();
            var lastChar = chars.Last();


            //Get the bounding box for the chunk of text
            var bottomLeft = firstChar.GetDescentLine().GetStartPoint();
            var topRight = lastChar.GetAscentLine().GetEndPoint();

            //Create a rectangle from it
            var rect = new Rectangle(
                                                    bottomLeft[Vector.I1],
                                                    bottomLeft[Vector.I2],
                                                    topRight[Vector.I1],
                                                    topRight[Vector.I2]
                                                    );

            //Add this to our main collection
            this.myPoints.Add(new RectAndText(rect, this.TextToSearchFor));
        }

        //public class PDFParser
        //{
        //    /// BT = Beginning of a text object operator
        //    /// ET = End of a text object operator
        //    /// Td move to the start of next line
        //    ///  5 Ts = superscript
        //    /// -5 Ts = subscript

        //    #region Fields

        //    #region _numberOfCharsToKeep
        //    /// <summary>
        //    /// The number of characters to keep, when extracting text.
        //    /// </summary>
        //    private static int _numberOfCharsToKeep = 15;
        //    #endregion

        //    #endregion



        //    #region ExtractTextFromPDFBytes
        //    /// <summary>
        //    /// This method processes an uncompressed Adobe (text) object
        //    /// and extracts text.
        //    /// </summary>
        //    /// <param name="input">uncompressed</param>
        //    /// <returns></returns>
        //    public string ExtractTextFromPDFBytes(byte[] input)
        //    {
        //        if (input == null || input.Length == 0)
        //            return "";

        //        try
        //        {
        //            string resultString = "";

        //            // Flag showing if we are we currently inside a text object
        //            bool inTextObject = false;

        //            // Flag showing if the next character is literal
        //            // e.g. '\\' to get a '\' character or '\(' to get '('
        //            bool nextLiteral = false;

        //            // () Bracket nesting level. Text appears inside ()
        //            int bracketDepth = 0;

        //            // Keep previous chars to get extract numbers etc.:
        //            char[] previousCharacters = new char[_numberOfCharsToKeep];
        //            for (int j = 0; j < _numberOfCharsToKeep; j++)
        //                previousCharacters[j] = ' ';


        //            for (int i = 0; i < input.Length; i++)
        //            {
        //                char c = (char)input[i];

        //                if (inTextObject)
        //                {
        //                    // Position the text
        //                    if (bracketDepth == 0)
        //                    {
        //                        if (CheckToken(new string[] { "TD", "Td" }, previousCharacters))
        //                        {
        //                            resultString += "\n\r";
        //                        }
        //                        else
        //                        {
        //                            if (CheckToken(new string[] { "'", "T*", "\"" }, previousCharacters))
        //                            {
        //                                resultString += "\n";
        //                            }
        //                            else
        //                            {
        //                                if (CheckToken(new string[] { "Tj" }, previousCharacters))
        //                                {
        //                                    resultString += " ";
        //                                }
        //                            }
        //                        }
        //                    }

        //                    // End of a text object, also go to a new line.
        //                    if (bracketDepth == 0 &&
        //                        CheckToken(new string[] { "ET" }, previousCharacters))
        //                    {

        //                        inTextObject = false;
        //                        resultString += " ";
        //                    }
        //                    else
        //                    {
        //                        // Start outputting text
        //                        if ((c == '(') && (bracketDepth == 0) && (!nextLiteral))
        //                        {
        //                            bracketDepth = 1;
        //                        }
        //                        else
        //                        {
        //                            // Stop outputting text
        //                            if ((c == ')') && (bracketDepth == 1) && (!nextLiteral))
        //                            {
        //                                bracketDepth = 0;
        //                            }
        //                            else
        //                            {
        //                                // Just a normal text character:
        //                                if (bracketDepth == 1)
        //                                {
        //                                    // Only print out next character no matter what.
        //                                    // Do not interpret.
        //                                    if (c == '\\' && !nextLiteral)
        //                                    {
        //                                        nextLiteral = true;
        //                                    }
        //                                    else
        //                                    {
        //                                        if (((c >= ' ') && (c <= '~')) ||
        //                                            ((c >= 128) && (c < 255)))
        //                                        {
        //                                            resultString += c.ToString();
        //                                        }

        //                                        nextLiteral = false;
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //                // Store the recent characters for
        //                // when we have to go back for a checking
        //                for (int j = 0; j < _numberOfCharsToKeep - 1; j++)
        //                {
        //                    previousCharacters[j] = previousCharacters[j + 1];
        //                }
        //                previousCharacters[_numberOfCharsToKeep - 1] = c;

        //                // Start of a text object
        //                if (!inTextObject && CheckToken(new string[] { "BT" }, previousCharacters))
        //                {
        //                    inTextObject = true;
        //                }
        //            }
        //            return resultString;
        //        }
        //        catch
        //        {
        //            return "";
        //        }
        //    }
        //    #endregion

        //    #region CheckToken
        //    /// <summary>
        //    /// Check if a certain 2 character token just came along (e.g. BT)
        //    /// </summary>
        //    /// <param name="search">the searched token</param>
        //    /// <param name="recent">the recent character array</param>
        //    /// <returns></returns>
        //    private bool CheckToken(string[] tokens, char[] recent)
        //    {
        //        foreach (string token in tokens)
        //        {
        //            if (token.Length > 1)
        //            {
        //                if ((recent[_numberOfCharsToKeep - 3] == token[0]) &&
        //                    (recent[_numberOfCharsToKeep - 2] == token[1]) &&
        //                    ((recent[_numberOfCharsToKeep - 1] == ' ') ||
        //                    (recent[_numberOfCharsToKeep - 1] == 0x0d) ||
        //                    (recent[_numberOfCharsToKeep - 1] == 0x0a)) &&
        //                    ((recent[_numberOfCharsToKeep - 4] == ' ') ||
        //                    (recent[_numberOfCharsToKeep - 4] == 0x0d) ||
        //                    (recent[_numberOfCharsToKeep - 4] == 0x0a))
        //                    )
        //                {
        //                    return true;
        //                }
        //            }
        //            else
        //            {
        //                return false;
        //            }

        //        }
        //        return false;
        //    }
        //    #endregion
        //}
    }
}