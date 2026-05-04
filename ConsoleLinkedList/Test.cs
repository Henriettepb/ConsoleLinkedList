using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLinkedList
{
    public class Test
    {
        public Tree givMigTree()
        {
            Tree theTree = new Tree();
            theTree.root = new Node();
            theTree.root.value = 10;
            theTree.root.left = new Node();
            theTree.root.left.value = 4;
            theTree.root.right = new Node();
            theTree.root.right.value = 20;
            theTree.root.left.left = new Node();
            theTree.root.left.left.value = 1;
            theTree.root.left.right = new Node();
            theTree.root.left.right.value = 7;
            theTree.root.right.left = new Node();
            theTree.root.right.left.value = 12;
            theTree.root.right.right = new Node();
            theTree.root.right.right.value = 30;

            return theTree;
        }
    }
}
