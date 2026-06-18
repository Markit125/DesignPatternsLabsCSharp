using DocumentPrinter;

class Program
{
    public static void Main(string[] args)
    {
        Document htmlDocument = new HTMLDocument();
        Document xmlDocument = new XMLDocument();

        htmlDocument.Print();
        xmlDocument.Print();
    }
}
