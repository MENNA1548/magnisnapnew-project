using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace intelligent_scissors
{
    internal class Node : IComparable<Node>
    {
        public int x {  get; set; }
        public int y { get; set; }
        public double distance { get; set; }
        public Node parent { get; set; }
        public bool isVisited { get; set; }
        

        public Node (int x, int y)   //identifies what a node is
        {
            this.x = x;
            this.y = y;
            distance = double.MaxValue;
            parent = null;
            isVisited = false;
        }

        public int CompareTo(Node other) //allows nodes to be compared so we can use this in the priority queue class
        {
            return this.distance.CompareTo(other.distance); // it takes a variable called other of type node
                                                            // and compares it with the node that we are working with
        }
    }
}
