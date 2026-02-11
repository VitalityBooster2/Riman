using NCalc;


namespace Rimman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            while (true)
            {
                Console.Write("Введите начало и конец разбиения через пробел: ");

                var t = Console.ReadLine().Split().ToList().Select(double.Parse).ToArray();
                Segment s = new(t[0], t[1]);

                Console.Write("Введите диаметр разбиения: ");
                double diametr = double.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Введите функцию от X: ");
                Expression e = new (Console.ReadLine());


                Console.WriteLine($"Value: {GetArea(FuncPartition(s, diametr).ToArray(), diametr, e)}"); 

                
            }
         
        }

       

        static double GetArea(Segment[] segments, double diametr, Expression func)
        {
            double area = 0;
            for (int i = 0; i < segments.Length; i++)
            {

                func.Parameters["x"] = GetMidPoint(segments[i]);
                area += ((double)func.Evaluate()) * diametr;
            }

            return area;
        }

        static double GetMidPoint(Segment segment) => (segment.End + segment.Start) / 2;
        
        static IEnumerable<Segment> FuncPartition(Segment segment, double diametr)
        {
            double prev = segment.Start;
            for (double i = prev+diametr; i <= segment.End; i+= diametr)
            {
                yield return new(prev,i);
                prev = i;
            }           
        } 


    }
    public class Segment(double start, double end)
    {
        public readonly double Length = end - start;

        public readonly double Start = start;

        public readonly double End = end;

        public override string ToString()
        {
            return $"{start}-{end}, Length: {Length}";
        }
    }
}
