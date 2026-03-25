using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_NEA
{
    internal class PriorityQueue
    {
        private int count , maxSize, head, tail;
        private int[] cards;
        private int setID;

        public PriorityQueue(int setID, int maxSize)
        {
            this.count = 0;
            this.setID = setID;
            this.maxSize = maxSize;
            this.cards = new int[maxSize];
        }

        public bool IsEmpty() 
        {
            if (count == 0)
                return true;
            else
                return false;
        }

        public void Enqueue(int cardID, int priority)
        {
            if (count == maxSize)  //Check if the queue is full, since should not be possible to add more cards than the max amount in the queue
                MessageBox.Show("Queue is full");
            else
            {
                if (priority == 1) 
                {
                    
                    head = (head - 1 + maxSize) % maxSize;
                    cards[head + count / 3] = cardID; // Add the card to the front third of the queue since priority is high
                    count++;
                }
                else if (priority == 0)
                {
                    cards[tail] = cardID; // Add the card to the back of the queue since priority is low
                    tail = (tail + 1) % maxSize;
                    count++;
                }
            }
        }

        public int Dequeue()
        {
            if (count == 0)
            {
                MessageBox.Show("Queue is empty");
                return -1; // Return -1 to indicate that the queue is empty
            }
            else
            {
                int cardID = cards[head];
                head = (head + 1) % maxSize;
                count--;
                return cardID; // Return the cardID of the dequeued card
            }
        }

    }
}
