using System.ComponentModel.DataAnnotations;

namespace StringExercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // exercise1();
            // exercise2();
            // exercise3();
            // exercise3_version2();
            // exercise4();
            exercise7();
        }


        static void exercise1()
        {
            Console.WriteLine("\nÉxercise 1!");

            string inputStr = "";
            Console.Write("\nInput a string! ");

            inputStr = Console.ReadLine();

            int strLength = 0;


            foreach (char c in inputStr)
            {
                strLength++;
            }

            Console.WriteLine("\nThe string has length of " + strLength + " characters");
        }

        static void exercise2()
        {
            Console.WriteLine("\nÉxercise 2!");

            string str1 = "";
            Console.Write("\nInput the first string! ");
            str1 = Console.ReadLine();

            string str2 = "";
            Console.Write("\nInput the second string! ");
            str2 = Console.ReadLine();

            int str1_length = 0;
            foreach (char c in str1)
            {
                str1_length++;
            }

            int str2_length = 0;
            foreach (char c in str2)
            {
                str2_length++;
            }

            if (str1_length != str2_length)
            {
                Console.WriteLine("\nThe two strings has different length and therefore are also different.");
            }
            else if (str1_length == str2_length)
            {
                bool sameString = false;

                for (int i = 0; i < str1_length; i++)
                {
                    if (str1[i] == str2[i])
                    {
                        sameString = true;
                    }
                    else
                    {
                        sameString = false;
                        break;
                    }
                }

                if (sameString)
                {
                    Console.WriteLine("\nThe length of the two strings are equal and they has the same content.");
                }
                else
                {
                    Console.WriteLine("\nThe length of the two strings are equal, but they have different content.");
                }
            }
        }

        static void exercise3()
        {
            Console.WriteLine("\nÉxercise 3!");

            string str = "";
            Console.Write("\nInput a string! ");
            str = Console.ReadLine();
            char[] strAsCharArray = new char[str.Length];

            for (int i = 0; i < str.Length; i++)
            {
                strAsCharArray[i] = char.Parse(str.Substring(i, 1));
            }

            Console.WriteLine("\nThe characters of the string are :\n");
            foreach (char c in strAsCharArray)
            {
                Console.Write(c + " ");
            }

            Console.WriteLine();
        }

        static void exercise3_version2()
        {
            Console.WriteLine("\nÉxercise 3 version2!");

            string str = "";
            Console.Write("\nInput a string! ");
            str = Console.ReadLine();

            Console.WriteLine("\nThe characters of the string are :\n");
            foreach (char c in str)
            {
                Console.Write(c + " ");
            }

            Console.WriteLine();
        }

        static void exercise4()
        {
            Console.WriteLine("\nÉxercise 4!");

            string str = "";
            Console.Write("\nInput a string! ");
            str = Console.ReadLine();

            int count = 0;
            foreach (char c in str)
            {
                if (c == char.Parse(" "))
                {
                    count++;
                }
            }
            int nbrOfWords = count + 1;
            Console.WriteLine("\nThe sentence contains " + nbrOfWords + " words");
        }

        static void exercise7()
        {
            Console.WriteLine("\nÉxercise 7!");

            string str = "";
            Console.Write("\nInput a 3 strings below! ");
            int i = 0;
            string[] strArray = new string[3];
            while (true)
            {
                strArray[i] = Console.ReadLine();
                if (i == 2)
                    break;
                i++;
            }

            // sort the array



            // if (String.Compare(strArray[0], "0", strArray[1], "0") > 0)
            if (String.Compare(strArray[0], 0, strArray[1], 0) > 0)
            {
                Console.WriteLine("strArray[0] är större än strArray[1]");
            }
            else
            {

                Console.WriteLine("strArray[0] är mindre än strArray[1]");
            }
        }
    }
}
