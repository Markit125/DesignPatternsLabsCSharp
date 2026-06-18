namespace DocumentPrinter
{
    internal abstract class Document
    {
        public void Print()
        {
            PrintHeader();
            PrintBody();
            PrintFooter();
        }

        public abstract void PrintHeader();
        public abstract void PrintBody();
        public abstract void PrintFooter();
    }

    internal class HTMLDocument : Document
    {
        public override void PrintHeader()
        {
            Console.WriteLine("Print HTML Document Header");
        }

        public override void PrintBody()
        {
            Console.WriteLine("Print HTML Document Body");
        }

        public override void PrintFooter()
        {
            Console.WriteLine("Print HTML Document Footer");
        }
    }

    internal class XMLDocument : Document
    {
        public override void PrintHeader()
        {
            Console.WriteLine("Print XML Document Header");
        }

        public override void PrintBody()
        {
            Console.WriteLine("Print XML Document Body");
        }

        public override void PrintFooter()
        {
            Console.WriteLine("Print XML Document Footer");
        }
    }
}
