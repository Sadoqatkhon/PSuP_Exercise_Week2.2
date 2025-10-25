using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSuP_Exercises_Week2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your password: ");
            string password1 = ReadPassword();

            string password2 = null;
            int i = 0;
            int maxattempts = 3;
            while (i < maxattempts) // 3 attempts
            {
                Console.Write("\nConfirm your password: ");
                password2 = ReadPassword();
                i++;

                if (password1.Equals(password2))
                {
                    Console.WriteLine("\nPassword confirmed successfully");
                    return; // it stops executing other remaining code in this loop
                }
                             

                // the purpose of extra if is:  to prevent showing "Try again" when the user has already used their all attempts
                // so it is another check
                // else always runs, but this if runs only when more tries remain
                if (i < maxattempts) // if passwords do not match, it every time shows this message
                {
                   Console.WriteLine("\nPasswords do not match.Try again.");
                   Console.WriteLine($"\n{maxattempts-i} attempts remaining");
                                        
                }
            }
            // after 3 attempts it shows error message
            Console.WriteLine("Error: too many failed attempts.");



        }


        static string ReadPassword()
        {

            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true); ///true - don't show the key in console

                if(key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if(key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b"); // erase the last *
                }

            }while (key.Key != ConsoleKey.Enter);

            Console.WriteLine(); // move to next line after pressing Enter
            return password;


        }


    }
}
