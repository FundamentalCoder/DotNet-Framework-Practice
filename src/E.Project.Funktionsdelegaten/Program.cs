using E.Project.Funktionsdelegaten;

namespace E.Project.Funktionsdelegaten
{
    class Program
    {

        delegate int Add(int a, int b);


        static void Main()
        {
            EventDemo();
            AddWithDelegate(DoAdd);
            AddWithFunc(DoAdd);

            AddWithDelegate((a, b) => a + b);
            AddWithDelegate(delegate(int a, int b)
                {
                    return a + b;
                }
            );
        }
        static int DoAdd(int a, int b)
        {
            return a + b;
        }
        static void AddWithDelegate(Add addMethode)
        {
            int result1 = addMethode(5, 10);
            Console.WriteLine(result1);

            int result2 = addMethode(1, 2);
            Console.WriteLine(result2);

        }

        static void AddWithFunc(Func<int, int, int> addMethode)
        {
            int result1 = addMethode(5, 10);
            Console.WriteLine(result1);

            int result2 = addMethode(1, 2);
            Console.WriteLine(result2);
        }

        #region EventDemo
        private static void EventDemo()
        {
            MyEventClass myEventClass = new MyEventClass();
            var sender = () => Console.WriteLine("Sender event wurde ausgelöst");
            myEventClass.MyEvent += OnEvent;
            myEventClass.Sender += sender;
            myEventClass.ReiseEvent();
            myEventClass.MyEvent -= OnEvent;
            myEventClass.Sender -= sender;

            Console.WriteLine();
            myEventClass.ReiseEvent();
            Console.WriteLine();

        }

        private static void OnEvent(object sender, EventArgs e)
        {
            Console.WriteLine("Event wurde ausgelöst");
        }
        #endregion
    }
}