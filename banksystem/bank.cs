using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banksystem
{
    public class Account  // klassen för konto
    {
        public int accountnumber;    // kontos id nummer
        public double moneyAmunt;    // hur mycket pengar som man har i kontot

        public Account(int accountnumber, double moneyAmunt) // själva så att man vet hur mycket pengar som är i varje konto
        {
            this.accountnumber = accountnumber;
            moneyAmunt = moneyAmunt;
        }

        public void PutIn(double value) // detta är om man ska sätta in pengar på ett konto
        {
            moneyAmunt = moneyAmunt + value;
        }

        public void PutUt(double value) // detta är om man ska ta ut pengar på ett konto
        {
            if (moneyAmunt >= value) // kollar om man har tillräkligt penagr
            {
                moneyAmunt = moneyAmunt - value;
            }
            else 
            {
                Console.WriteLine("You do not have enough to do this transaction");  // säger om man inte har tillräklig med pemnagr
            }
        }

        public void ShowTheMoney(double value) // för att vissa penagr
        {
            Console.WriteLine("You have " + value + " dollars");
            
        }
    }

    public class Customer // klassen för kunderna 
    {
        public string Namn;  // gör deras namn
        public Account account;    //gör konto

        public Customer(string namn, double startMoney)    // gör ett nytt konto
        {
            Namn = namn;    // när man har ssatt namn för man ahr gjort ettv nyt konto
            account = new Account(new Random().Next(1, 9999), startMoney);  // det sätts även ett konto nummer fast med kontos som är random mellan 1 och 9999
        }
        
        public void ShowTheCustomer() // detta har man för att vissa sina onteer
        {
            Console.WriteLine("Customers name is " + Namn + ", there account is " + account.accountnumber + " and they have " + account.moneyAmunt + " dollars" );
        }
    }

    public class Bank // klassen för banken 
    {
        public List<Customer> Custermers = new List<Customer>();  // gör en lista över kunderna 

        public void AddCustemer(string name, double value) // där man kan lägga till kunder
        {
            Customer newy = new Customer(name, value);   // ny kunde man namn och deras väde
            Custermers.Add(newy);   // lägger till i list
            Console.WriteLine("The bank has gained a new customer");  // brättar att de har gjort tidigare steg
        }

        public void RemoveCustomer(string namn) // Delen för att ta bort en kund
        {
            Customer found = Custermers.Find(k => k.Namn == namn); // leter i listan efter det namnet som man skrev in 
            if (found != null) // kollar om man hittade kunden 
            {
                Custermers.Remove(found);   // tar bort nament från listan Custermaers
                Console.WriteLine("The customer " + found + " has been removed");  // säger att man har tagit bort kunden
            }
            else 
            {
                Console.WriteLine("The customer " + found + " was not found");  // skriver om att man inte hittade kunden eftersom att den ligger under en (else)
            }
        }

        public void ShowAllCustomers() // detta är typ för att man ska vissa alla kunderna 
        {
            if (Custermers.Count == 0) // kollar om det ens finns finsn kunder i banken
            {
                Console.WriteLine("There are no customers yet"); //säger att man är brok och har igena kunder
            }
            else 
            {
                foreach(Customer k in Custermers)  // går igenom alla obejekten k (kunder) i custermers och sen vissa alla med att kalla metodern showThe custemers 
                {
                    k.ShowTheCustomer();
                }
            }
        }

    } 

    
}
