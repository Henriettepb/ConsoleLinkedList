using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLinkedList
{
    public class Tree
    {
        public Node root;
        public void printTræet()
        {
            List<Node> PrintListe = new List<Node>();
            List<Node> BørneListen = new List<Node>();

            //step 1.
            PrintListe.Add(root);
            // klar til loop
            while (PrintListe.Count > 0)
            {
                BørneListen = new List<Node>();
                Console.WriteLine("-------new level--------");
                while (PrintListe.Count > 0)
                {
                    //vi tager en ud og sletter den fra listen
                    Node parent = PrintListe[0];
                    PrintListe.Remove(parent);
                    //print value hos parent
                    Console.WriteLine(parent.value);
                    //-------Flyt parent børn over i listen---
                    if (parent.left != null)
                    {
                        BørneListen.Add(parent.left);
                    }
                    if (parent.right != null)
                    {
                        BørneListen.Add(parent.right);
                    }

                }
                // flyt børn til parentlisten
                PrintListe = BørneListen;
            }
        }
        int kassenr = 1;
        public void træ(Node n)
        {
            string tal = n.value.ToString();
            if(tal.Length==1)
            {
                tal = "0" + tal;
            }
            if (kassenr == 1)
            {
                ConsoleTegner.TegnKasse(30, 1, tal);
            }
            if (kassenr == 2)
            {
                ConsoleTegner.TegnStreg(25, 4, 30, 3);
                ConsoleTegner.TegnKasse(20, 4, tal);
            }
            if (kassenr ==3)
            {
                ConsoleTegner.TegnStreg(35, 3, 40, 4);
                ConsoleTegner.TegnKasse(40, 4, tal);

            }
            if (kassenr==4)
            {
                ConsoleTegner.TegnStreg(15, 7, 20, 6);
                ConsoleTegner.TegnKasse(15, 7, tal);

            }
            if (kassenr ==5)
            {
                ConsoleTegner.TegnStreg(25, 6, 30, 7);
                ConsoleTegner.TegnKasse(25, 7, tal);

            }
            if (kassenr==6)
            {
                ConsoleTegner.TegnStreg(35, 7, 40, 6);
                ConsoleTegner.TegnKasse(35, 7, tal);
            }
            if (kassenr==7)
            {

                ConsoleTegner.TegnStreg(45, 6, 50, 7);
                ConsoleTegner.TegnKasse(45, 7, tal);
            }
            kassenr++;

        }
        public void KasseTræ()
        {
            List<Node> PrintListe = new List<Node>();
            List<Node> BørneListen = new List<Node>();

            //step 1.
            PrintListe.Add(root);
            // klar til loop
            while (PrintListe.Count > 0)
            {
                BørneListen = new List<Node>();
                while (PrintListe.Count > 0)
                {
                    //vi tager en ud og sletter den fra listen
                    Node parent = PrintListe[0];
                    PrintListe.Remove(parent);
                    //print value hos parent
                    træ(parent);
                    

                    //-------Flyt parent børn over i listen---
                    if (parent.left != null)
                    {
                        BørneListen.Add(parent.left);
                    }
                    if (parent.right != null)
                    {
                        BørneListen.Add(parent.right);
                    }

                }
                // flyt børn til parentlisten
                PrintListe = BørneListen;

            }
        }
    }
}
