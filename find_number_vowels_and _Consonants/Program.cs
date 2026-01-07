using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace find_number_vowels_and__Consonants
{
    internal class Program
    {
        //Breakpoint is used for debugging the code purpose we used.
        //If you want to delete all breakpoints we can go for debug menu=>deleteallbreakpoints (option you can click)
        //=   (single equal to is assignment opertor ,it is used to assign the righthandside values to lefthandside variable)
        //==(comparision opertor),it is used to compare the righthandside value and left hand side value both are matched not.if it is matched it is true.if it is not matched it is false
        static void Main(string[] args)
        {//statrting of main method
         //===========Start here=============
         //datatype variablename;
            string inputstring;//variable declartion(but values are not assigned here)
            int i, len, vowels, consonants;//multiple variable declartion(but values are not assigned here)
            inputstring = "HelloHyderabadHowareyouHaiabcgoodbad";
            vowels = 0;//initial value assign to variable 
            consonants = 0;//initial value assign to variable
            len = inputstring.Length;//.length is used to find or caluclate  the length of given string
            for (i = 0; i < len; i++)
            {// True||fALSE=>True
                if (inputstring[i] == 'a' || inputstring[i] == 'e' ||
                inputstring[i] == 'i' || inputstring[i] == 'o' ||
                inputstring[i] == 'u' || inputstring[i] == 'A' ||
                inputstring[i] == 'E' || inputstring[i] == 'I' ||
                inputstring[i] == 'O' || inputstring[i] == 'U')
                {
                    vowels++;//here ++ is increment opertor,it increment 1 value(vowels=vowels+1)
                }
                else if ((inputstring[i] >= 'a' && inputstring[i] <= 'z') ||
                (inputstring[i] >= 'A' && inputstring[i] <= 'Z'))
                {//++ is increase your initial value.
                    consonants++;////here ++ is increment opertor,it increment 1 value(consonants=consonants+1)
                }
            }
            Console.WriteLine("Vowels count " + vowels);
            Console.WriteLine("Consonants count " + consonants);
            Console.ReadLine();



            //==============Ends here==========
        }//ending of main method
    }
}
