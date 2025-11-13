using CustomListProject;

class Program
{
    static void Main()
    {
        var list = new CustomList<int>();
        list.Add(10);
        list.Add(20);
        list.Insert(1, 15);
        Console.WriteLine(list.Count);
    }
}
