using System.Collections;
using EcoResiduos.Contracts;

namespace EcoResiduos.DynamicStructure
{
    public class Node<T>
    {
        public T Data { get; set; }
        public Node<T>? Next { get; set; }
        public Node<T>? Back { get; set; }

        public Node(T data)
        {
            Data = data;
        }
    }

   
    /// Lista doblemente enlazada propia (la del proyecto de Estructura de Datos, mejorada).
    /// REFACTOR respecto a la versión anterior:
    

    public class Lista<T> : IListOperation<T>, IEnumerable<T>
    {
        private Node<T>? _head;
        private Node<T>? _last;
        private int _count;

        public int Count
        {
            get { return _count; }
        }

        public bool IsEmpty
        {
            get { return _head == null; }
        }

        // ------------------ Operaciones básicas ------------------
        public void Add(T data)
        {
            var n = new Node<T>(data);
            if (_head == null)
            {
                _head = n;
                _last = n;
            }
            else
            {
                n.Back = _last;
                _last!.Next = n;
                _last = n;
            }
            _count++;
        }

        public void Delete(int position)
        {
            if (position < 0 || position >= _count) return;
            Node<T> temp = _head!;
            for (int i = 0; i < position; i++)
                temp = temp.Next!;
            Desenlazar(temp);
        }

        public void Delete(T data)
        {
            var comparador = EqualityComparer<T>.Default;
            Node<T>? temp = _head;
            while (temp != null && !comparador.Equals(temp.Data, data))
                temp = temp.Next;
            if (temp != null)
                Desenlazar(temp);
        }

        /// Saca el nodo de la cadena uniendo su anterior con su siguiente
        private void Desenlazar(Node<T> nodo)
        {
            if (nodo.Back == null) _head = nodo.Next; else nodo.Back.Next = nodo.Next;
            if (nodo.Next == null) _last = nodo.Back; else nodo.Next.Back = nodo.Back;
            _count--;
        }

        public T? ElementAt(int position)
        {
            if (position < 0 || position >= _count) return default;
            Node<T> temp = _head!;
            for (int i = 0; i < position; i++)
                temp = temp.Next!;
            return temp.Data;
        }

        public void Set(int index, T data)
        {
            if (index < 0 || index >= _count) return;
            Node<T> temp = _head!;
            for (int i = 0; i < index; i++)
                temp = temp.Next!;
            temp.Data = data;
        }

        public void Clear()
        {
            _head = _last = null;
            _count = 0;
        }

        /// Copia la lista a un arreglo (los algoritmos de ordenamiento trabajan sobre arreglos).
        public T[] ToArray()
        {
            var arreglo = new T[_count];
            int i = 0;
            foreach (T dato in this)
                arreglo[i++] = dato;
            return arreglo;
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node<T>? temp = _head;
            while (temp != null)
            {
                yield return temp.Data;
                temp = temp.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
