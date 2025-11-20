using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20251120_IteratorDemo
{
    public class MyQueue<T>: IEnumerable
    {
        private Node _head;

        public MyQueue()
        {
            _head = null;
        }

        public void Enqueue(T item)
        {
            Node newNode = new Node(item);

            if (_head == null)
            {
                _head = newNode;
            }
            else
            {
                Node current = _head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        public bool Empty
        {
            get
            { 
                return _head == null; 
            }
            
        }   

        public T Dequeue()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Queue is empty.");
            }

            T result = _head.Data;
            _head = _head.Next;

            return result;
        }

        public IEnumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        private struct Enumerator : IEnumerator
        {
            private MyQueue<T> _source;
            private Node _current;
            private bool _started;

            public Enumerator(MyQueue<T> source)
            {
                _source = source;
                //_current = _source._head;    
                _current = null;
                _started = false;
            }
            public object Current
            {
                get
                {
                    if (_current == null)
                    {
                        throw new InvalidOperationException();
                    }

                    return _current.Data;
                }
            }
            public bool MoveNext()
            {
                if (!_started)
                {
                    _current = _source._head;
                    _started = true;
                }
                else
                {
                    if (_current != null)
                    {
                        _current = _current.Next;
                    }
                }

                return _current != null;
            }
            public void Reset()
            {
                //_current = _source._head;
                _current = null;
                _started = false;
            }
        }

        //private IEnumerator<T> GetGenericEnumerator()
        //{
        //    Node current = _head;
        //    while (current != null)
        //    {
        //        yield return current.Data;
        //        current = current.Next;
        //    }
        //}

        private class Node
        {
            public T Data;
            public Node Next;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }
    }
}
