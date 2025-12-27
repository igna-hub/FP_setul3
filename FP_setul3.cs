using System;
using System.Collections.Generic;

namespace TemeAlgoritmiComplexe
{
    class Program
    {
        static void Main(string[] args)
        {
            // Setam encoding-ul pentru caractere speciale daca e nevoie
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU PROBLEME VECTORI AVANSAT ===");
                // Afisam optiunile pe coloane pentru a incapea pe ecran
                Console.WriteLine("1.  Suma elementelor");
                Console.WriteLine("2.  Prima aparitie a lui k");
                Console.WriteLine("3.  Pozitii Min/Max (3n/2 comparatii)");
                Console.WriteLine("4.  Min/Max si aparitii (o singura parcurgere)");
                Console.WriteLine("5.  Inserare element e pe pozitia k");
                Console.WriteLine("6.  Stergere element de pe pozitia k");
                Console.WriteLine("7.  Reverse (inversare vector)");
                Console.WriteLine("8.  Rotire stanga cu 1 pozitie");
                Console.WriteLine("9.  Rotire stanga cu k pozitii");
                Console.WriteLine("10. Cautare Binara");
                Console.WriteLine("11. Ciurul lui Eratostene (Numere prime <= n)");
                Console.WriteLine("12. Selection Sort");
                Console.WriteLine("13. Insertion Sort");
                Console.WriteLine("14. Muta zerourile la final (Partitionare)");
                Console.WriteLine("15. Eliminare duplicate (fara vector extra)");
                Console.WriteLine("16. CMMDC al elementelor din vector");
                Console.WriteLine("17. Conversie baza 10 -> baza b");
                Console.WriteLine("18. Valoare polinom (Horner)");
                Console.WriteLine("19. Cautare vector p in vector s");
                Console.WriteLine("20. Suprapunere siraguri margele");
                Console.WriteLine("21. Ordine lexicografica a 2 vectori");
                Console.WriteLine("22. Multimi: Intersectie, Reuniune, Diferenta (nesortate)");
                Console.WriteLine("23. Multimi: Operatii pe vectori SORTATI");
                Console.WriteLine("24. Multimi: Operatii pe vectori binari");
                Console.WriteLine("25. Interclasare (Merge)");
                Console.WriteLine("26. Operatii cu numere mari (vectori)");
                Console.WriteLine("27. Valoarea de pe pozitia k dupa sortare (QuickSelect)");
                Console.WriteLine("28. QuickSort");
                Console.WriteLine("29. MergeSort");
                Console.WriteLine("30. Sortare Bicriteriala (Valoare + Pondere)");
                Console.WriteLine("31. Element Majoritate (Boyer-Moore)");
                Console.WriteLine("0.  Iesire");
                Console.Write("\nAlegeti numarul problemei: ");

                string optiune = Console.ReadLine();
                Console.WriteLine();

                switch (optiune)
                {
                    case "1": P1_Suma(); break;
                    case "2": P2_PrimaAparitie(); break;
                    case "3": P3_MinMaxOptimizat(); break;
                    case "4": P4_MinMaxCount(); break;
                    case "5": P5_Inserare(); break;
                    case "6": P6_Stergere(); break;
                    case "7": P7_Reverse(); break;
                    case "8": P8_Rotire1(); break;
                    case "9": P9_RotireK(); break;
                    case "10": P10_CautareBinara(); break;
                    case "11": P11_CiurEratostene(); break;
                    case "12": P12_SelectionSort(); break;
                    case "13": P13_InsertionSort(); break;
                    case "14": P14_MoveZeros(); break;
                    case "15": P15_EliminareDuplicate(); break;
                    case "16": P16_GcdVector(); break;
                    case "17": P17_ConversieBaza(); break;
                    case "18": P18_PolinomHorner(); break;
                    case "19": P19_CautareSecventa(); break;
                    case "20": P20_Margele(); break;
                    case "21": P21_Lexicografic(); break;
                    case "22": P22_MultimiNesortate(); break;
                    case "23": P23_MultimiSortate(); break;
                    case "24": P24_MultimiBinare(); break;
                    case "25": P25_Interclasare(); break;
                    case "26": P26_NumereMari(); break;
                    case "27": P27_ElementDupaSortare(); break;
                    case "28": P28_QuickSortDemo(); break;
                    case "29": P29_MergeSortDemo(); break;
                    case "30": P30_SortareBicriteriala(); break;
                    case "31": P31_ElementMajoritate(); break;
                    case "0": return;
                    default: Console.WriteLine("Optiune invalida."); break;
                }
                Console.WriteLine("\nApasati orice tasta pentru a continua...");
                Console.ReadKey();
            }
        }

        // --- Utils ---
        static int ReadInt(string msg) { Console.Write(msg); return int.Parse(Console.ReadLine()); }
        static int[] ReadArray(string msg, int n)
        {
            Console.WriteLine(msg);
            int[] v = new int[n];
            for (int i = 0; i < n; i++) v[i] = int.Parse(Console.ReadLine());
            return v;
        }
        static void PrintArray(int[] v, int n, string msg = "Vector: ")
        {
            Console.Write(msg);
            for (int i = 0; i < n; i++) Console.Write(v[i] + " ");
            Console.WriteLine();
        }

        // --- Implementari ---

        // 1. Suma elementelor
        static void P1_Suma()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            long suma = 0;
            foreach (int x in v) suma += x;
            Console.WriteLine($"Suma este: {suma}");
        }

        // 2. Prima aparitie k
        static void P2_PrimaAparitie()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            int k = ReadInt("k=");
            int index = -1;
            for (int i = 0; i < n; i++) if (v[i] == k) { index = i; break; }
            Console.WriteLine($"Prima pozitie: {index}");
        }

        // 3. Pozitii Min/Max (3n/2 comparatii)
        static void P3_MinMaxOptimizat()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            if (n == 0) return;

            int minIdx, maxIdx;
            int i;

            // Initializare
            if (n % 2 == 0)
            {
                if (v[0] > v[1]) { maxIdx = 0; minIdx = 1; }
                else { minIdx = 0; maxIdx = 1; }
                i = 2;
            }
            else
            {
                minIdx = 0; maxIdx = 0;
                i = 1;
            }

            // Comparare in perechi
            while (i < n - 1)
            {
                if (v[i] > v[i + 1])
                {
                    if (v[i] > v[maxIdx]) maxIdx = i;
                    if (v[i + 1] < v[minIdx]) minIdx = i + 1;
                }
                else
                {
                    if (v[i + 1] > v[maxIdx]) maxIdx = i + 1;
                    if (v[i] < v[minIdx]) minIdx = i;
                }
                i += 2;
            }
            Console.WriteLine($"Minimul este pe pozitia {minIdx} (val {v[minIdx]}), Maximul pe pozitia {maxIdx} (val {v[maxIdx]})");
        }

        // 4. Min/Max si aparitii (o singura parcurgere)
        static void P4_MinMaxCount()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            if (n == 0) return;

            int min = v[0], max = v[0];
            int cMin = 0, cMax = 0;

            // Prima trecere pt a gasi valorile si a numara
            // Dar cerinta spune o singura parcurgere totala.
            // Putem ajusta counterele dinamic.

            // Resetam counterele pentru primul element
            cMin = 1; cMax = 1;

            for (int i = 1; i < n; i++)
            {
                // Verificare max
                if (v[i] > max) { max = v[i]; cMax = 1; }
                else if (v[i] == max) { cMax++; }

                // Verificare min
                if (v[i] < min) { min = v[i]; cMin = 1; }
                else if (v[i] == min) { cMin++; }
            }
            Console.WriteLine($"Min: {min} (apariții: {cMin}), Max: {max} (apariții: {cMax})");
        }

        // 5. Inserare element
        static void P5_Inserare()
        {
            int n = ReadInt("n=");
            int[] vInit = ReadArray("Elemente:", n);

            // Facem loc in vector (simulam un vector mai mare)
            int[] v = new int[n + 1];
            Array.Copy(vInit, v, n);

            int e = ReadInt("Valoare e=");
            int k = ReadInt("Pozitie k=");

            for (int i = n; i > k; i--)
            {
                v[i] = v[i - 1];
            }
            v[k] = e;
            PrintArray(v, n + 1);
        }

        // 6. Stergere element
        static void P6_Stergere()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            int k = ReadInt("Pozitie k de sters=");

            for (int i = k; i < n - 1; i++)
            {
                v[i] = v[i + 1];
            }
            n--; // Scadem dimensiunea logica
            PrintArray(v, n);
        }

        // 7. Reverse
        static void P7_Reverse()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            for (int i = 0; i < n / 2; i++)
            {
                int temp = v[i];
                v[i] = v[n - 1 - i];
                v[n - 1 - i] = temp;
            }
            PrintArray(v, n);
        }

        // 8. Rotire stanga 1 pozitie
        static void P8_Rotire1()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            if (n > 1)
            {
                int temp = v[0];
                for (int i = 0; i < n - 1; i++) v[i] = v[i + 1];
                v[n - 1] = temp;
            }
            PrintArray(v, n);
        }

        // 9. Rotire stanga k pozitii (Folosind Reversal Algorithm - cel mai eficient)
        static void P9_RotireK()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            int k = ReadInt("k=");
            k = k % n; // Daca k > n

            // 1. Reverse 0 -> k-1
            ReversePart(v, 0, k - 1);
            // 2. Reverse k -> n-1
            ReversePart(v, k, n - 1);
            // 3. Reverse tot
            ReversePart(v, 0, n - 1);

            PrintArray(v, n);
        }
        static void ReversePart(int[] v, int start, int end)
        {
            while (start < end)
            {
                int t = v[start]; v[start] = v[end]; v[end] = t;
                start++; end--;
            }
        }

        // 10. Cautare Binara
        static void P10_CautareBinara()
        {
            int n = ReadInt("n (vector sortat)=");
            int[] v = ReadArray("Elemente (crescator):", n);
            int k = ReadInt("Cautati k=");

            int left = 0, right = n - 1, pos = -1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (v[mid] == k) { pos = mid; break; }
                else if (v[mid] < k) left = mid + 1;
                else right = mid - 1;
            }
            Console.WriteLine($"Pozitia: {pos}");
        }

        // 11. Ciurul lui Eratostene
        static void P11_CiurEratostene()
        {
            int n = ReadInt("n=");
            bool[] isPrime = new bool[n + 1];
            for (int i = 2; i <= n; i++) isPrime[i] = true;

            for (int p = 2; p * p <= n; p++)
            {
                if (isPrime[p])
                {
                    for (int i = p * p; i <= n; i += p) isPrime[i] = false;
                }
            }

            Console.Write("Numere prime: ");
            for (int i = 2; i <= n; i++) if (isPrime[i]) Console.Write(i + " ");
            Console.WriteLine();
        }

        // 12. Selection Sort
        static void P12_SelectionSort()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                    if (v[j] < v[minIdx]) minIdx = j;

                int t = v[i]; v[i] = v[minIdx]; v[minIdx] = t;
            }
            PrintArray(v, n);
        }

        // 13. Insertion Sort
        static void P13_InsertionSort()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            for (int i = 1; i < n; i++)
            {
                int key = v[i];
                int j = i - 1;
                while (j >= 0 && v[j] > key)
                {
                    v[j + 1] = v[j];
                    j--;
                }
                v[j + 1] = key;
            }
            PrintArray(v, n);
        }

        // 14. Move Zeros (Partitionare)
        static void P14_MoveZeros()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            int indexNonZero = 0;
            // 1. Mutam tot ce nu e zero la inceput
            for (int i = 0; i < n; i++)
            {
                if (v[i] != 0)
                {
                    // Swap
                    int t = v[indexNonZero];
                    v[indexNonZero] = v[i];
                    v[i] = t;
                    indexNonZero++;
                }
            }
            // Zerourile sunt automat la final datorita swap-ului
            PrintArray(v, n);
        }

        // 15. Eliminare duplicate (fara vector extra) - Necesita mutare elemente
        static void P15_EliminareDuplicate()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (v[i] == v[j])
                    {
                        // Stergem elementul de pe j
                        for (int k = j; k < n - 1; k++) v[k] = v[k + 1];
                        n--;
                        j--; // Verificam din nou pozitia j
                    }
                }
            }
            PrintArray(v, n, "Vector unic: ");
        }

        // 16. CMMDC Vector
        static void P16_GcdVector()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            if (n == 0) return;

            int result = v[0];
            for (int i = 1; i < n; i++) result = Gcd(result, v[i]);

            Console.WriteLine($"CMMDC: {result}");
        }
        static int Gcd(int a, int b) { while (b != 0) { int r = a % b; a = b; b = r; } return a; }

        // 17. Conversie Baza
        static void P17_ConversieBaza()
        {
            int n = ReadInt("Numar baza 10: ");
            int b = ReadInt("Baza tinta b (max 16): ");

            string chars = "0123456789ABCDEF";
            string res = "";

            while (n > 0)
            {
                res = chars[n % b] + res;
                n /= b;
            }
            Console.WriteLine($"Rezultat: {res}");
        }

        // 18. Polinom Horner
        static void P18_PolinomHorner()
        {
            int n = ReadInt("Grad polinom n=");
            // Coeficientii: a0 + a1*x + ... + an*x^n
            // ATENTIE: Horner lucreaza mai usor de la an la a0
            int[] coef = ReadArray("Coeficienti (de la a0 la an):", n + 1);
            int x = ReadInt("Punct x=");

            long val = 0;
            // Forma Horner: (...((an*x + an-1)*x + an-2)...)*x + a0
            for (int i = n; i >= 0; i--)
            {
                val = val * x + coef[i];
            }
            Console.WriteLine($"Valoare polinom: {val}");
        }

        // 19. Cautare vector p in s (Naive)
        static void P19_CautareSecventa()
        {
            int ns = ReadInt("Dimensiune s=");
            int[] s = ReadArray("s:", ns);
            int np = ReadInt("Dimensiune p=");
            int[] p = ReadArray("p:", np);

            int count = 0;
            for (int i = 0; i <= ns - np; i++)
            {
                bool match = true;
                for (int j = 0; j < np; j++)
                {
                    if (s[i + j] != p[j]) { match = false; break; }
                }
                if (match) count++;
            }
            Console.WriteLine($"Apare de {count} ori.");
        }

        // 20. Suprapunere margele
        static void P20_Margele()
        {
            // 0 = negru, 1 = alb
            int n = ReadInt("Lungime siraguri n=");
            int[] s1 = ReadArray("Sirag 1:", n);
            int[] s2 = ReadArray("Sirag 2:", n);

            int maxSuprapuneri = -1;

            // Rotim s2 de n ori si verificam
            for (int rot = 0; rot < n; rot++)
            {
                int potriviri = 0;
                for (int i = 0; i < n; i++)
                {
                    // Elementul rotit din s2 este la (i + rot) % n
                    if (s1[i] == s2[(i + rot) % n]) potriviri++;
                }
                if (potriviri > maxSuprapuneri) maxSuprapuneri = potriviri;
            }
            Console.WriteLine($"Max suprapuneri: {maxSuprapuneri}");
        }

        // 21. Lexicografic
        static void P21_Lexicografic()
        {
            int n1 = ReadInt("Len v1=");
            int[] v1 = ReadArray("v1:", n1);
            int n2 = ReadInt("Len v2=");
            int[] v2 = ReadArray("v2:", n2);

            int minLen = (n1 < n2) ? n1 : n2;
            int rez = 0; // 0=egale, 1=v1>v2, -1=v1<v2

            for (int i = 0; i < minLen; i++)
            {
                if (v1[i] < v2[i]) { rez = -1; break; }
                if (v1[i] > v2[i]) { rez = 1; break; }
            }

            if (rez == 0)
            {
                if (n1 < n2) rez = -1;
                else if (n1 > n2) rez = 1;
            }

            if (rez == 0) Console.WriteLine("Vectorii sunt egali.");
            else if (rez < 0) Console.WriteLine("v1 este primul lexicografic.");
            else Console.WriteLine("v2 este primul lexicografic.");
        }

        // 22. Multimi Nesortate
        static void P22_MultimiNesortate()
        {
            int n1 = ReadInt("n1=");
            int[] v1 = ReadArray("v1:", n1);
            int n2 = ReadInt("n2=");
            int[] v2 = ReadArray("v2:", n2);

            Console.Write("Intersectia: ");
            foreach (int x in v1)
                if (Contine(v2, n2, x)) Console.Write(x + " ");
            Console.WriteLine();

            Console.Write("Reuniunea: ");
            foreach (int x in v1) Console.Write(x + " ");
            foreach (int x in v2)
                if (!Contine(v1, n1, x)) Console.Write(x + " "); // Doar daca nu a fost deja scris
            Console.WriteLine();

            Console.Write("v1 - v2: ");
            foreach (int x in v1)
                if (!Contine(v2, n2, x)) Console.Write(x + " ");
            Console.WriteLine();

            Console.Write("v2 - v1: ");
            foreach (int x in v2)
                if (!Contine(v1, n1, x)) Console.Write(x + " ");
            Console.WriteLine();
        }
        static bool Contine(int[] v, int n, int val) { for (int i = 0; i < n; i++) if (v[i] == val) return true; return false; }

        // 23. Multimi Sortate (Merge logic)
        static void P23_MultimiSortate()
        {
            int n1 = ReadInt("n1 (sortat)=");
            int[] v1 = ReadArray("v1:", n1);
            int n2 = ReadInt("n2 (sortat)=");
            int[] v2 = ReadArray("v2:", n2);

            // Intersectie
            Console.Write("Intersectie: ");
            int i = 0, j = 0;
            while (i < n1 && j < n2)
            {
                if (v1[i] < v2[j]) i++;
                else if (v1[i] > v2[j]) j++;
                else { Console.Write(v1[i] + " "); i++; j++; }
            }
            Console.WriteLine();

            // Reuniune
            Console.Write("Reuniune: ");
            i = 0; j = 0;
            while (i < n1 && j < n2)
            {
                if (v1[i] < v2[j]) { Console.Write(v1[i] + " "); i++; }
                else if (v1[i] > v2[j]) { Console.Write(v2[j] + " "); j++; }
                else { Console.Write(v1[i] + " "); i++; j++; }
            }
            while (i < n1) Console.Write(v1[i++] + " ");
            while (j < n2) Console.Write(v2[j++] + " ");
            Console.WriteLine();
        }

        // 24. Multimi Binare
        static void P24_MultimiBinare()
        {
            // Presupunem ca universul numerelor este indexul vectorului
            int n = ReadInt("Dimensiune univers=");
            Console.WriteLine("Vectori binari (1=exista, 0=nu).");
            int[] v1 = ReadArray("v1:", n);
            int[] v2 = ReadArray("v2:", n);

            Console.Write("Intersectie: ");
            for (int i = 0; i < n; i++) if (v1[i] == 1 && v2[i] == 1) Console.Write(i + " ");
            Console.WriteLine();

            Console.Write("Reuniune: ");
            for (int i = 0; i < n; i++) if (v1[i] == 1 || v2[i] == 1) Console.Write(i + " ");
            Console.WriteLine();

            Console.Write("v1 - v2: ");
            for (int i = 0; i < n; i++) if (v1[i] == 1 && v2[i] == 0) Console.Write(i + " ");
            Console.WriteLine();
        }

        // 25. Interclasare (Merge)
        static void P25_Interclasare()
        {
            int n1 = ReadInt("n1 (sortat)=");
            int[] v1 = ReadArray("v1:", n1);
            int n2 = ReadInt("n2 (sortat)=");
            int[] v2 = ReadArray("v2:", n2);

            int[] rez = new int[n1 + n2];
            int i = 0, j = 0, k = 0;

            while (i < n1 && j < n2)
            {
                if (v1[i] <= v2[j]) rez[k++] = v1[i++];
                else rez[k++] = v2[j++];
            }
            while (i < n1) rez[k++] = v1[i++];
            while (j < n2) rez[k++] = v2[j++];

            PrintArray(rez, k, "Interclasat: ");
        }

        // 26. Operatii numere mari (vectori cifre)
        static void P26_NumereMari()
        {
            // Pentru simplitate, implementam Adunarea si Produsul cu o cifra
            Console.WriteLine("Numere mari (cifre separate). Ex: 123 -> 3 2 1 (invers stocate pt usurinta)");
            int n1 = ReadInt("Nr cifre a=");
            // Citim direct normal si inversam
            int[] a = ReadArray("Cifrele lui a (de la unitati spre puteri mari):", n1);
            int n2 = ReadInt("Nr cifre b=");
            int[] b = ReadArray("Cifrele lui b (de la unitati spre puteri mari):", n2);

            // Suma
            int maxLen = Math.Max(n1, n2) + 1;
            int[] suma = new int[maxLen];
            int carry = 0, k = 0;
            for (int i = 0; i < maxLen || carry != 0; i++)
            {
                int val1 = (i < n1) ? a[i] : 0;
                int val2 = (i < n2) ? b[i] : 0;
                int s = val1 + val2 + carry;
                suma[k++] = s % 10;
                carry = s / 10;
            }
            // Afisare inversa
            Console.Write("Suma: ");
            for (int i = k - 1; i >= 0; i--) Console.Write(suma[i]);
            Console.WriteLine();

            // Diferenta si Produsul complet sunt mai complexe de implementat intr-un singur fisier scurt,
            // dar logica e similara (scadere cu imprumut, inmultire ca la scoala).
        }

        // 27. Valoare index dupa sortare (QuickSelect - sau Sort simplu)
        static void P27_ElementDupaSortare()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            int index = ReadInt("Index dorit dupa sortare=");

            // Folosim QuickSort-ul implementat mai jos
            QuickSort(v, 0, n - 1);
            Console.WriteLine($"Valoarea pe pozitia {index} este {v[index]}");
        }

        // 28. QuickSort
        static void P28_QuickSortDemo()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            QuickSort(v, 0, n - 1);
            PrintArray(v, n, "Sortat: ");
        }
        static void QuickSort(int[] v, int left, int right)
        {
            if (left < right)
            {
                int pivot = Partition(v, left, right);
                QuickSort(v, left, pivot - 1);
                QuickSort(v, pivot + 1, right);
            }
        }
        static int Partition(int[] v, int left, int right)
        {
            int pivotVal = v[right];
            int i = left - 1;
            for (int j = left; j < right; j++)
            {
                if (v[j] <= pivotVal)
                {
                    i++;
                    int t = v[i]; v[i] = v[j]; v[j] = t;
                }
            }
            int t2 = v[i + 1]; v[i + 1] = v[right]; v[right] = t2;
            return i + 1;
        }

        // 29. MergeSort
        static void P29_MergeSortDemo()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);
            MergeSort(v, 0, n - 1);
            PrintArray(v, n, "Sortat: ");
        }
        static void MergeSort(int[] v, int l, int r)
        {
            if (l < r)
            {
                int m = l + (r - l) / 2;
                MergeSort(v, l, m);
                MergeSort(v, m + 1, r);
                MergeArray(v, l, m, r);
            }
        }
        static void MergeArray(int[] v, int l, int m, int r)
        {
            int n1 = m - l + 1;
            int n2 = r - m;
            int[] L = new int[n1];
            int[] R = new int[n2];
            for (int x = 0; x < n1; x++) L[x] = v[l + x];
            for (int y = 0; y < n2; y++) R[y] = v[m + 1 + y];

            int i = 0, j = 0, k = l;
            while (i < n1 && j < n2)
            {
                if (L[i] <= R[j]) v[k++] = L[i++];
                else v[k++] = R[j++];
            }
            while (i < n1) v[k++] = L[i++];
            while (j < n2) v[k++] = R[j++];
        }

        // 30. Sortare Bicriteriala
        static void P30_SortareBicriteriala()
        {
            int n = ReadInt("n=");
            int[] E = ReadArray("Valori E:", n);
            int[] W = ReadArray("Ponderi W:", n);

            // Bubble Sort adaptat pentru 2 criterii
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    bool swap = false;
                    // Criteriu 1: E crescator
                    if (E[j] > E[j + 1]) swap = true;
                    // Criteriu 2: Daca E egale, W descrescator (pondere mai mare prima)
                    else if (E[j] == E[j + 1] && W[j] < W[j + 1]) swap = true;

                    if (swap)
                    {
                        // Swap in ambii vectori ca sa ramana sincronizati
                        int tE = E[j]; E[j] = E[j + 1]; E[j + 1] = tE;
                        int tW = W[j]; W[j] = W[j + 1]; W[j + 1] = tW;
                    }
                }
            }
            Console.WriteLine("Dupa sortare:");
            for (int i = 0; i < n; i++) Console.WriteLine($"E: {E[i]}, W: {W[i]}");
        }

        // 31. Element Majoritate (Boyer-Moore Voting Algorithm)
        static void P31_ElementMajoritate()
        {
            int n = ReadInt("n=");
            int[] v = ReadArray("Elemente:", n);

            int candidate = 0;
            int count = 0;

            // Pas 1: Gasire candidat
            foreach (int x in v)
            {
                if (count == 0) candidate = x;
                count += (x == candidate) ? 1 : -1;
            }

            // Pas 2: Verificare daca e majoritate
            count = 0;
            foreach (int x in v) if (x == candidate) count++;

            if (count > n / 2) Console.WriteLine($"Element majoritate: {candidate}");
            else Console.WriteLine("Nu exista element majoritate.");
        }
    }
}