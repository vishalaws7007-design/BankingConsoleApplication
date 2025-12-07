using BankApplication.Model;
using BankApplication.Services;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("****** Welcome to Our Bank ********");
        bool loginStatus = true;

        do
        {
            using var db = new AppDbContext();
            Console.WriteLine("1. Login \n2. Sign Up \n3. Exit");
            string userInput = Console.ReadLine();

            if (userInput == "1")
            {
                Console.Clear();
                Console.WriteLine("Enter Username:");
                string username = Console.ReadLine();
                Console.WriteLine("Enter Password:");
                string password = Console.ReadLine();

                var login = new Login_View();
                bool isUserLogin = login.Login(username, password);

                if (isUserLogin)
                {
                    var CilibSecore =0;
                    Console.Clear();
                    Console.WriteLine("****** Banking Services *****");
                    Console.WriteLine("1. Account Details");
                    Console.WriteLine("2. Transactions");
                    Console.WriteLine("3. Loans");
                    Console.WriteLine("4. CIBIL Score");    
                    Console.WriteLine("5. Bank-to-Bank Transfer");
                    Console.WriteLine("6. Mobile Number Transfer");
                    userInput= Console.ReadLine();
                    if (userInput.Contains("1"))
                    {
                        var obj = new Account_view();
                        obj.Account_Details(username);
                    }
                    if (userInput.Contains("2")) {
                      Console.Clear();
                        var obj = new Transaction_View();
                        obj.transaction(username);
                     }
                    if (userInput.Contains("6"))
                    {   Console.Clear();
                        //  
                        var obj = new PhoneTransfer_View();
                        Console.WriteLine("Enter Phone Number");
                        var Phone_number =Console.ReadLine();
                        Console.WriteLine("Enter Amount");
                        var amount =Console.ReadLine();
                      var status=  obj.PhoneTransfer(username,Phone_number,amount);

                    }
                    if (userInput.Contains("5"))
                    {
                        Console.Clear();
                        var obj = new Bank_view();
                        Console.WriteLine("Enter Bank Account Number");
                        var bankAccount= Console.ReadLine();
                        Console.WriteLine("Enter Amount");
                        var amount =Console.ReadLine();
                        obj.Bank(username,bankAccount,amount);
                    }
                    if (userInput.Contains("3"))
                    {
                        Console.Clear();
                        Console.WriteLine("1.Get Loan \n2.LoansInfo");
                       string a=  Console.ReadLine();
                        var obj = new Loan_View();
                        if (a.Contains("1"))
                        { 
                            var obj1 = new GetCibilScore();
                            obj.Get_Loan(username, obj1.CibilScore(username));
                        }
                        if(a.Contains("2")){
                            obj.DisplayLoaninfo(username);
                        }
                    

                    }
                    if (userInput.Contains("4"))
                    {
                       Console.Clear() ;
                       var obj = new GetCibilScore();
                      CilibSecore = obj.CibilScore(username);

                    }

                }
                else
                {
                    Console.WriteLine("Invalid login. Try again.");
                }
            }
            else if (userInput == "2")
            {
                Console.Clear();
                Console.WriteLine("******** Please Enter Below Details ********");
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();
                Console.Write("Phone Number: ");
                string phoneNumber = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Username: ");
                string username = Console.ReadLine();

                var userExists = db.Logins.Any(x => x.Username == username)
                                 || db.Signups.Any(x => x.username == username);

                if (userExists)
                {
                    Console.WriteLine($"This username '{username}' already exists. Please choose another.");
                    username = Console.ReadLine();
                }

                var signup = new Signup_view();
                signup.SignUp(username, password, name, phoneNumber, email);

                Console.WriteLine("Signup successful!");
            }
            else if (userInput == "3")
            {
                loginStatus = false;
            }
            else
            {
                Console.WriteLine("Invalid input. Please try again.");
            }

        } while (loginStatus);
    }
}