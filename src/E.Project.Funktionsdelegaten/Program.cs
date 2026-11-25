using E.Project.Funktionsdelegaten;

namespace E.Project.YieldReturn
{
    class Program
    {
        static void Main()
        {

            MyEventClass myEventClass = new MyEventClass();

            myEventClass.MyEvent += OnEvent;
            myEventClass.ReiseEvent();
            myEventClass.MyEvent -= OnEvent;
            Console.WriteLine();
        }
        private static void OnEvent(object sender, EventArgs e)
        {
            Console.WriteLine("Event wurde ausgelöst");
        }
    }
}