using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Hanoi
{
    internal class Hanoi
    {
        private int q;
        public Stack<int> From { get; private set; } = new Stack<int>();
        public Stack<int> Buffer { get; private set; } = new Stack<int>();
        public Stack<int> To { get; private set; } = new Stack<int>();

        public Hanoi(int q = 5)
        {
            this.q = q;
            Initialize(q);
        }

        private void Initialize(int q)
        {
            for (int i = q - 1; i > 0; i--)
            {
                From.Push(i);
            }
        }

        public void StartSolving()
        {
            Solve(q, From, Buffer, To);
        }

        public void Solve(int q, Stack<int> From, Stack<int> Buffer, Stack<int> To)
        {
            if (q == 0)
            {
                return;
            }

            Solve(q - 1, From, To, Buffer);

            if (From.Count > 0)
            {
                To.Push(From.Pop());
            }

            Solve(q - 1, Buffer, From, To);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("Left: ");
            foreach (var element in From)
            {
                sb.Append(element.ToString() + " ");
            }
            sb.Append("\n");

            sb.Append("Middle: ");
            foreach (var element in Buffer)
            {
                sb.Append(element.ToString() + " ");
            }
            sb.Append("\n");

            sb.Append("Right: ");
            foreach (var element in To)
            {
                sb.Append(element.ToString() + " ");
            }
            sb.Append("\n");

            return sb.ToString();
        }
    }
}
