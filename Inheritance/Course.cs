class Course
{
    internal string courseName;
    internal int duration;

    public Course(string courseName, int duration)
    {
        this.courseName = courseName;
        this.duration = duration;
    }

    public virtual void GetCourseStatus()
    {
        Console.WriteLine($"course name is: {courseName}");
        Console.WriteLine($"duration in months: {duration}");
    }
}

class OnlineCourse : Course
{
    internal string platform;
    internal bool isRecorded;

    public OnlineCourse(string courseName, int duration,string platform,bool isRecorded) : base(courseName, duration)
    {
        this.platform = platform;
        this.isRecorded = isRecorded;
    }

    public override void GetCourseStatus()
    {
        Console.WriteLine($"course name is: {courseName}");
        Console.WriteLine($"duration in months: {duration}");
        Console.WriteLine($"platfomr name is: {platform}");
        Console.WriteLine($"is lectures are recorded: {isRecorded}");
    }
}

class PaidOnlineCourse : OnlineCourse
{
    internal double fee;
    internal double discount;

    public PaidOnlineCourse(string courseName, int duration, string platform, bool isRecorded,double fee,double discount) :
        base(courseName, duration, platform, isRecorded)
    {
        this.fee = fee;
        this.discount = discount;
    }

    public override void GetCourseStatus()
    {
        Console.WriteLine($"course name is: {courseName}");
        Console.WriteLine($"duration in months: {duration}");
        Console.WriteLine($"platfomr name is: {platform}");
        Console.WriteLine($"is lectures are recorded: {isRecorded}");
        Console.WriteLine($"fee is: {fee}");
        Console.WriteLine($"discount in percentage is: {discount}");
    }
}