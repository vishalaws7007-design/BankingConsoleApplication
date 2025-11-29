using BankApplication.Model;
using BankApplication.Services;
using System;
using System.Globalization;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("****** Welcome in Our Bank ********");
        bool Login_status = true;
        do
        {
            using var db = new AppDbContext();
            Console.WriteLine("1.Login \n2.SignUP \n3. Exist");
            string userinput = Console.ReadLine();
            if (userinput.Contains("1"))
            {
                Console.Clear();
                Console.WriteLine("Enter UserName");
                string Name = Console.ReadLine();
                Console.WriteLine("Enter Your Password");
                string password = Console.ReadLine();
                // Correct way to query
                var login = new Login_View();
                login.Login(Name, password);
            }
            else if (userinput.Contains("2"))
            {  Console.Clear();
                Console.WriteLine("********Please Enter below Details******");
                Console.WriteLine("Please Enter Your Name");
                string Name = Console.ReadLine();
                Console.WriteLine("Please Enter Your Password");
                string Password = Console.ReadLine();
                Console.WriteLine("Please Enter Your Phone Number");
                string PhoneNumber = Console.ReadLine();
                Console.WriteLine("Please Enter your Email");
                string Email = Console.ReadLine();
                Console.WriteLine("Enter Your User name");
                string username = Console.ReadLine();
                var userName_db = db.Logins.Where(x => x.Username == username).ToList();
                if (userName_db.Count != 0)
                {
                    Console.WriteLine("This username" + username + "already exist");
                    Console.WriteLine("Enter Your User name");
                    username = Console.ReadLine();

                }

                var sign_obj = new Signup_view();
                sign_obj.SignUp(username, Password, Name, PhoneNumber, Email);

            }
            else if(userinput.Contains("3"))
            {
                Login_status =false;
            }
            else
            {
                Console.WriteLine("Give Right Input");
            }

        }
        while (Login_status);


    }
}