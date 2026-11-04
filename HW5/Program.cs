public class program()
{
    public static void Main()
    {
        LibraryMember member1 = new LibraryMember("Emma", 4);
        LibraryMember member2 = new LibraryMember("James", 10);
            
            member1.CalcTotalFine();
            member1.printinfo();
            member2.CalcTotalFine();
            member2.printinfo();
            Console.Write(LibraryMember.getMemberCount());
    }
}