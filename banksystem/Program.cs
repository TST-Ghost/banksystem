 namespace banksystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();    // bank namn bank = en ny bank
            bool playing = true; // to keep it prettyyyy

            while (playing)      // menuy där man kan välja att man vill ha med typ shit
            {
                Console.WriteLine("Welcome to my bank");    // velkomnar en till min fina bank
                Console.WriteLine("Pick from the meny what you want to do"); // frågar vad man vill göra 
                Console.WriteLine("Enter new customers/1");   //   om man vill lägga in en ny kund
                Console.WriteLine("Remove customer/2");   //ta bort en kund
                Console.WriteLine("Show all customers/3");   // vissar alla ens kudne
                Console.WriteLine("Deposit money/4");   // lägg in pengar$$$$4
                Console.WriteLine("Withdraw money/5");  // ta ut pengar :(
                Console.WriteLine("Exit/6");   // går ut 

                string menyAnser = Console.ReadLine();   // stringar en svar 

                Console.Clear();  // rengör allt 
                if (menyAnser == "1")   // om man valde 1 i menyn 
                {
                    Console.WriteLine("Whats the perosnes namn?");  // skriver in allt som man behöver för en ny kund
                    string namn = Console.ReadLine();
                    Console.WriteLine("Whats the start money?");
                    double value = Convert.ToDouble(Console.ReadLine());
                    bank.AddCustemer(namn,value);
                    Console.Clear();  // rengör allt
                }

                else if (menyAnser == "2")   // om man valde 2 i menyn 
                {
                    Console.WriteLine("What is the name of the customer you want to remove?");  // frågar efetr namnet för den man vill ta bort
                    string name = Console.ReadLine();  // stringar svaret 
                    bank.RemoveCustomer(name);  //tar bort denn
                    Console.Clear();  // rengör allt
                }

                else if (menyAnser == "3")    // om man valde 3 i menyn 
                {
                    bank.ShowAllCustomers();  // vissa alla kunder
                   
                }

                else if (menyAnser == "4")      // om man valde 4 i menyn 
                {
                    Console.WriteLine("What is the name of the accunt, you want to add money in?");   // välj konto, sätt in money
                    string name = Console.ReadLine(); // stringar namnett 
                    Customer customer = bank.Custermers.Find(k => k.Namn == name); // kolalr lisstan efter perosnen
                    if(customer != null)  // kollar så att man hittar kunden
                    {
                        Console.WriteLine("How much money do you want to put in?");  // fårgar hur mycket pengar man vill sätta in 
                        double valuePutIn = Convert.ToDouble(Console.ReadLine());  //spara svaret
                        customer.account.PutIn(valuePutIn);  //sätter in pengarna
                        customer.account.ShowTheMoney(customer.account.moneyAmunt); // visar alla pengar
                        
                    }
                    else 
                    {
                        Console.WriteLine("Customer wasen't found");  //skriuver om man inte hittar kunden 

                    }
                    Console.Clear();  // rengör allt
                }

                else if (menyAnser == "5")    // om man valde 5 i menyn 
                {
                    Console.WriteLine("What is the name of the accunt, you want to remove money from?");  // exeakt samma sak som 4 men man tar ut pengar istället
                    string name = Console.ReadLine();
                    Customer customer = bank.Custermers.Find(k => k.Namn == name);
                    if (customer != null)
                    {
                        Console.WriteLine("How much money do you want to take out?");
                        double valuePutOut = Convert.ToDouble(Console.ReadLine());
                        customer.account.PutUt(valuePutOut);
                        customer.account.ShowTheMoney(customer.account.moneyAmunt);

                    }
                    else
                    {
                        Console.WriteLine("Customer wasen't found");
                    }
                    Console.Clear();  // rengör allt
                }

                else if (menyAnser == "6")   // stänger allt   // om man valde 6 i menyn 
                {
                    Console.WriteLine("End program");
                    break;
                }
                else // stänger allt om man svara något annat
                {
                    break;
                }


            }

        }
    }
}
