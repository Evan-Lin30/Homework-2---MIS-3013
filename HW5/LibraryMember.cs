public class LibraryMember
{
    public string MemberName;
    public int OverdueDays;
    private int totalFine;
    private static int memberCount = 0;

    public LibraryMember(string memberName, int overdueDays)
    {
        MemberName = memberName;
        OverdueDays = overdueDays;
        memberCount++;
        CalcTotalFine();
    }

    public void CalcTotalFine()
    {
        totalFine = 0;
        if (OverdueDays > 0)
        {
            totalFine = OverdueDays * 5;
        }
        if (OverdueDays > 7)
        {
            totalFine += 10;
        }
    }

    public void printinfo()
    {
        Console.WriteLine($"{MemberName} owes ${totalFine} in fines.");
    }

    public static int getMemberCount()
    {
        return memberCount;
    }
}