namespace Market
{

    class IntQueue
    {
        private List<int> items;

        public IntQueue() //Constructor
        {
            items = new List<int>();
        }

        public void Enqueue(int item)
        {
            items.Add(item);
        }

        public int Dequeue()
        {
            if (IsEmpty()) throw new Exception("Queue is empty!");
            int item = items[0];
            items.RemoveAt(0);
            return item;
        }

        public bool IsEmpty()
        {
            return items.Count == 0;
        }

    }  //methods: Enqueue, Dequeue, IsEmpty

    public class PQ
    {
        private List<int> items;

        public PQ() //Constructor
        {
            items = new List<int>();
        }

        public void Insert(int item)
        {
            if (items.Count == 0)
            {
                items.Add(item);
            }
            else
            {
                //Find the smallest integer that is greater than item and insert item to its index:
                int i = 0;
                bool found = false;
                while (i < items.Count)
                {
                    if (item < items[i])
                    {
                        items.Insert(i, item);
                        found = true;
                        break;
                    }
                    i++;
                }

                //if we dont find any integer greater than item(item will be the greatest in items list):
                if (!found)
                {
                    items.Add(item);
                }
            }
        }

        public int Remove()
        {
            if (IsEmpty()) throw new Exception("PQ is empty!");
            int item = items[0];
            items.RemoveAt(0);
            return item;
        }

        public bool IsEmpty()
        {
            return items.Count == 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] itemsInCarts = { 7, 9, 5, 4, 15, 21, 6, 13, 3, 2 };
            const double scanTimePerItem = 2.7;

            //a:
            Console.WriteLine("****************************************************A****************************************************");
            IntQueue intqueue = new IntQueue(); //Construct our normal queue
            Array.ForEach(itemsInCarts, intqueue.Enqueue); //put the integers at itemsInCarts to this queue

            Console.WriteLine("{0,-10} | {1,-15} | {2,-15}", "Order", "Item Count", "Completion Time (s)");
            Console.WriteLine(new string('-', 50));

            double currentTimeA = 0;
            double totalTimeA = 0;
            int count = 0;

            while (!intqueue.IsEmpty())
            {
                int itemsOfThisCostumer = intqueue.Dequeue();

                //Calculating processTime:
                double processTime = itemsOfThisCostumer * scanTimePerItem;

                //Set the current time:
                currentTimeA += processTime;

                
                totalTimeA += currentTimeA;
                count++;

                Console.WriteLine($"Costumer {count,-2} | {itemsOfThisCostumer,-15} | {currentTimeA,-15:F2}");
            }

            double averageA = totalTimeA / count;
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"the average completion time for customers(Queue): {averageA:F2} s\n");

            Console.WriteLine("*********************************************************************************************************");



            Console.WriteLine("\n\n\n");




            //b:
            Console.WriteLine("****************************************************B****************************************************");
            PQ priorityQueue = new PQ();//Construct our Priority queue
            Array.ForEach(itemsInCarts, priorityQueue.Insert); //put the integers at itemsInCarts to this pq

            Console.WriteLine("{0,-10} | {1,-15} | {2,-15}", "Order", "Item Count", "Completion Time (s)");
            Console.WriteLine(new string('-', 50));

            double currentTimeB = 0;
            double totalTimeB = 0;
            count = 0;

            while (!priorityQueue.IsEmpty())
            {
                int items = priorityQueue.Remove();

                //Calculating processTime:
                double processTime = items * scanTimePerItem;

                //Set the current time:
                currentTimeB += processTime;


                totalTimeB += currentTimeB;
                count++;

                Console.WriteLine($"Costumer {count,-2} | {items,-15} | {currentTimeB,-15:F2}");
            }

            double averageB = totalTimeB / count;
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"the average completion time for customers(PQ): {averageB:F2} s\n");



            Console.WriteLine("*********************************************************************************************************");



            Console.WriteLine("\n\n\n");





            Console.WriteLine("If we use PQ the avarage completion time for customers will decreased! Because the amount of items in a customers cart will have effect to the completion time of all customers after him/her.");

            Console.ReadLine();
        } 
    }
}
