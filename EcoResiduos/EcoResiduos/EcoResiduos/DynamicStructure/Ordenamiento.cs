namespace EcoResiduos.DynamicStructure
{
    public static class Ordenamiento
    {
        public static long QuickSort<T>(T[] arreglo, Comparison<T> comparar)
        {
            long comparaciones = 0;
            if (arreglo.Length > 1)
                QuickSort(arreglo, 0, arreglo.Length - 1, comparar, ref comparaciones);
            return comparaciones;
        }

        private static void QuickSort<T>(T[] a, int izq, int der, Comparison<T> comparar, ref long comps)
        {
            while (izq < der)
            {
                int p = Particion(a, izq, der, comparar, ref comps);
                if (p - izq < der - p)
                {
                    QuickSort(a, izq, p, comparar, ref comps);
                    izq = p + 1;
                }
                else
                {
                    QuickSort(a, p + 1, der, comparar, ref comps);
                    der = p;
                }
            }
        }

        private static int Particion<T>(T[] a, int izq, int der, Comparison<T> comparar, ref long comps)
        {
            T pivote = a[izq + (der - izq) / 2];
            int i = izq - 1;
            int j = der + 1;
            while (true)
            {
                do { i++; comps++; } while (comparar(a[i], pivote) < 0);
                do { j--; comps++; } while (comparar(a[j], pivote) > 0);
                if (i >= j) return j;
                (a[i], a[j]) = (a[j], a[i]);
            }
        }

        public static int BusquedaBinaria<T, K>(T[] arreglo, K clave, Func<T, K> obtenerClave, out int comparaciones)
            where K : IComparable<K>
        {
            comparaciones = 0;
            int izq = 0, der = arreglo.Length;
            while (izq < der)
            {
                int medio = izq + (der - izq) / 2;
                comparaciones++;
                if (obtenerClave(arreglo[medio]).CompareTo(clave) < 0)
                    izq = medio + 1;
                else
                    der = medio;
            }
            return izq;
        }
    }
}
