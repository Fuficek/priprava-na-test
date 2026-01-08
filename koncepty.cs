/*
 * PŘÍPRAVA NA TEST - STATISTIKA A OBRAZCE
 * Všechny možné varianty úloh pro test
 */

using System;
using System.Linq;

namespace PripravaNaTest
{
    class Program
    {
        static void Main(string[] args)
        {
            // ============================================
            // ČÁST 1: GENEROVÁNÍ NÁHODNÝCH ČÍSEL
            // ============================================

            // Parametry - BUDOU SE MĚNIT V RŮZNÝCH VARIANTÁCH
            int n = 15;        // Počet čísel
            int dm = 0;        // Dolní mez (min hodnota)
            int hm = 10;       // Horní mez (max hodnota)

            // Generování náhodných čísel
            Random rnd = new Random();
            int[] cisla = new int[n];

            Console.WriteLine("Náhodně vygenerovaná čísla jsou:");
            for (int i = 0; i < n; i++)
            {
                cisla[i] = rnd.Next(dm, hm + 1);  // +1 protože Next je exclusive na horní mezi
                Console.Write(cisla[i] + ", ");
            }
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 2: ZÁKLADNÍ STATISTIKY
            // ============================================

            // MAXIMUM - největší číslo
            int maximum = cisla.Max();
            Console.WriteLine("Maximum: " + maximum);

            // Kolikrát se maximum vyskytuje
            int pocetMaxima = 0;
            foreach (int c in cisla)
            {
                if (c == maximum)
                    pocetMaxima++;
            }
            Console.WriteLine("Maximum se vyskytuje " + pocetMaxima + "x");

            // Všechny pozice maxima
            Console.Write("Pozice maxima: ");
            for (int i = 0; i < cisla.Length; i++)
            {
                if (cisla[i] == maximum)
                    Console.Write((i + 1) + "; ");  // +1 protože počítáme od 1
            }
            Console.WriteLine("\n-----");

            // MINIMUM - nejmenší číslo
            int minimum = cisla.Min();
            Console.WriteLine("Minimum: " + minimum);

            // Kolikrát se minimum vyskytuje
            int pocetMinima = 0;
            foreach (int c in cisla)
            {
                if (c == minimum)
                    pocetMinima++;
            }
            Console.WriteLine("Minimum se vyskytuje " + pocetMinima + "x");

            // Všechny pozice minima
            Console.Write("Pozice minima: ");
            for (int i = 0; i < cisla.Length; i++)
            {
                if (cisla[i] == minimum)
                    Console.Write((i + 1) + "; ");
            }
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 3: ŘAZENÍ
            // ============================================

            // BUBBLE SORT (Bublinkové řazení)
            // Princip: Porovnává sousední prvky a prohazuje je, dokud není pole seřazené
            // Největší prvek "probublá" na konec pole
            int[] bubbleSort = (int[])cisla.Clone();
            for (int i = 0; i < bubbleSort.Length - 1; i++)
            {
                for (int j = 0; j < bubbleSort.Length - 1 - i; j++)
                {
                    if (bubbleSort[j] > bubbleSort[j + 1])
                    {
                        int temp = bubbleSort[j];
                        bubbleSort[j] = bubbleSort[j + 1];
                        bubbleSort[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Pole seřazené Bubble sortem:");
            foreach (int c in bubbleSort)
            {
                Console.Write(c + ", ");
            }
            Console.WriteLine("\n-----");

            // SELECTION SORT (Řazení výběrem)
            // Princip: Najde minimum v neseřazené části a přesune ho na začátek
            int[] selectionSort = (int[])cisla.Clone();
            for (int i = 0; i < selectionSort.Length - 1; i++)
            {
                // Najdi index minima v neseřazené části
                int minIndex = i;
                for (int j = i + 1; j < selectionSort.Length; j++)
                {
                    if (selectionSort[j] < selectionSort[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // Prohoď minimum s prvním prvkem neseřazené části
                if (minIndex != i)
                {
                    int temp = selectionSort[i];
                    selectionSort[i] = selectionSort[minIndex];
                    selectionSort[minIndex] = temp;
                }
            }

            Console.WriteLine("Pole seřazené Selection sortem:");
            foreach (int c in selectionSort)
            {
                Console.Write(c + ", ");
            }
            Console.WriteLine("\n-----");

            // INSERTION SORT (Řazení vkládáním)
            // Princip: Vkládá prvky z neseřazené části na správné místo v seřazené části
            // Jako když řadíš karty v ruce
            int[] insertionSort = (int[])cisla.Clone();
            for (int i = 1; i < insertionSort.Length; i++)
            {
                int klic = insertionSort[i];  // Prvek který chceme vložit
                int j = i - 1;

                // Posuň všechny větší prvky doprava
                while (j >= 0 && insertionSort[j] > klic)
                {
                    insertionSort[j + 1] = insertionSort[j];
                    j--;
                }

                // Vlož klíč na správné místo
                insertionSort[j + 1] = klic;
            }

            Console.WriteLine("Pole seřazené Insertion sortem:");
            foreach (int c in insertionSort)
            {
                Console.Write(c + ", ");
            }
            Console.WriteLine("\n-----");

            // SHAKER SORT (Koktejlové řazení)
            // Princip: Vylepšený Bubble Sort - řadí střídavě zleva doprava a zprava doleva
            int[] shakerSort = (int[])cisla.Clone();
            bool swapped = true;
            int start = 0;
            int end = shakerSort.Length - 1;

            while (swapped)
            {
                swapped = false;

                // Projdi zleva doprava
                for (int i = start; i < end; i++)
                {
                    if (shakerSort[i] > shakerSort[i + 1])
                    {
                        int temp = shakerSort[i];
                        shakerSort[i] = shakerSort[i + 1];
                        shakerSort[i + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                swapped = false;
                end--;

                // Projdi zprava doleva
                for (int i = end - 1; i >= start; i--)
                {
                    if (shakerSort[i] > shakerSort[i + 1])
                    {
                        int temp = shakerSort[i];
                        shakerSort[i] = shakerSort[i + 1];
                        shakerSort[i + 1] = temp;
                        swapped = true;
                    }
                }

                start++;
            }

            Console.WriteLine("Pole seřazené Shaker sortem:");
            foreach (int c in shakerSort)
            {
                Console.Write(c + ", ");
            }
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 4: MODUS (NEJČASTĚJŠÍ HODNOTA)
            // ============================================

            // Najdi nejčastější hodnotu
            int modus = cisla[0];
            int maxPocet = 0;

            for (int i = 0; i < cisla.Length; i++)
            {
                int pocet = 0;
                for (int j = 0; j < cisla.Length; j++)
                {
                    if (cisla[j] == cisla[i])
                        pocet++;
                }

                if (pocet > maxPocet)
                {
                    maxPocet = pocet;
                    modus = cisla[i];
                }
            }

            Console.WriteLine("Druhé největší číslo (modus): " + modus);
            Console.WriteLine("Třetí největší číslo: " + shakerSort[shakerSort.Length - 3]);
            Console.WriteLine("Čtvrté největší číslo: " + shakerSort[shakerSort.Length - 4]);
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 5: MEDIÁN (PROSTŘEDNÍ HODNOTA)
            // ============================================

            double median;
            if (shakerSort.Length % 2 == 0)
            {
                // Sudý počet - průměr dvou prostředních
                int stred1 = shakerSort.Length / 2 - 1;
                int stred2 = shakerSort.Length / 2;
                median = (shakerSort[stred1] + shakerSort[stred2]) / 2.0;
            }
            else
            {
                // Lichý počet - prostřední prvek
                median = shakerSort[shakerSort.Length / 2];
            }

            Console.WriteLine("Medián generovaných čísel = " + median);
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 6: PŘEVEDENÍ DO BINÁRNÍ SOUSTAVY
            // ============================================

            // Najdi čtvrté největší číslo
            int ctvrteNejvetsi = shakerSort[shakerSort.Length - 4];

            // Převod na binární
            string binary = Convert.ToString(ctvrteNejvetsi, 2);

            // Alternativně vlastní algoritmus:
            string binarniVlastni = "";
            int temp = ctvrteNejvetsi;
            while (temp > 0)
            {
                binarniVlastni = (temp % 2) + binarniVlastni;
                temp = temp / 2;
            }

            Console.WriteLine($"Čtvrté největší číslo převedené do binární soustavy: {ctvrteNejvetsi}(2) = {binary}");
            Console.WriteLine("\n-----");

            // ============================================
            // ČÁST 7: KRESLENÍ OBRAZCŮ HVĚZDIČKAMI
            // ============================================

            Console.WriteLine("OBRAZCE:");
            Console.WriteLine();

            // ============================================
            // NASTAVENÍ ROZMĚRŮ OBRAZCŮ
            // ============================================
            // TU MŮŽEŠ ZMĚNIT ŠÍŘKU A VÝŠKU PRO VŠECHNY OBRAZCE!

            int vyska = (int)median;                        // Změň na cokoliv, např: int vyska = 7;
            int sirka = shakerSort[shakerSort.Length - 3];  // Změň na cokoliv, např: int sirka = 10;

            // Alternativně můžeš zadat hodnoty přímo:
            // int vyska = 6;
            // int sirka = 7;

            Console.WriteLine($"Rozměry obrazců: výška = {vyska}, šířka = {sirka}");
            Console.WriteLine();

            // VARIANTA 1: KŘÍŽ / PLUS
            Console.WriteLine("KŘÍŽ / PLUS:");

            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    // Střed vertikální čáry nebo horizontální čára uprostřed
                    if (j == sirka / 2 || i == vyska / 2)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 2: PLNÝ OBDÉLNÍK
            Console.WriteLine("PLNÝ OBDÉLNÍK:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 3: PRÁZDNÝ OBDÉLNÍK (JEN OKRAJE)
            Console.WriteLine("PRÁZDNÝ OBDÉLNÍK:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    // První nebo poslední řádek, NEBO první nebo poslední sloupec
                    if (i == 0 || i == vyska - 1 || j == 0 || j == sirka - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 4: TROJÚHELNÍK (LEVÝ DOLNÍ)
            Console.WriteLine("TROJÚHELNÍK - levý dolní:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 5: TROJÚHELNÍK (PRAVÝ DOLNÍ)
            Console.WriteLine("TROJÚHELNÍK - pravý dolní:");
            for (int i = 0; i < vyska; i++)
            {
                // Mezery
                for (int j = 0; j < vyska - i - 1; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 6: TROJÚHELNÍK (LEVÝ HORNÍ)
            Console.WriteLine("TROJÚHELNÍK - levý horní:");
            for (int i = vyska; i > 0; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 7: TROJÚHELNÍK (PRAVÝ HORNÍ)
            Console.WriteLine("TROJÚHELNÍK - pravý horní:");
            for (int i = vyska; i > 0; i--)
            {
                // Mezery
                for (int j = 0; j < vyska - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 8: TROJÚHELNÍK (ROVNORAMENNÝ - ŠPIČKA NAHOŘE)
            Console.WriteLine("TROJÚHELNÍK - rovnoramenný (špička nahoře):");
            for (int i = 0; i < vyska; i++)
            {
                // Mezery
                for (int j = 0; j < vyska - i - 1; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i + 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 9: TROJÚHELNÍK (ROVNORAMENNÝ - ŠPIČKA DOLE)
            Console.WriteLine("TROJÚHELNÍK - rovnoramenný (špička dole):");
            for (int i = vyska; i > 0; i--)
            {
                // Mezery
                for (int j = 0; j < vyska - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i - 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 10: KOSOČTVEREC / DIAMANT
            Console.WriteLine("KOSOČTVEREC / DIAMANT:");
            // Horní polovina (včetně středu)
            for (int i = 0; i < vyska / 2 + 1; i++)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i + 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            // Dolní polovina
            for (int i = vyska / 2 - 1; i >= 0; i--)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i + 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 11: ŠIPKA DOPRAVA
            Console.WriteLine("ŠIPKA DOPRAVA:");
            // Horní polovina
            for (int i = 0; i < vyska / 2 + 1; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            // Dolní polovina
            for (int i = vyska / 2 - 1; i >= 0; i--)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 12: ŠIPKA DOLEVA
            Console.WriteLine("ŠIPKA DOLEVA:");
            // Horní polovina
            for (int i = 0; i < vyska / 2 + 1; i++)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            // Dolní polovina
            for (int i = vyska / 2 - 1; i >= 0; i--)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 13: ŠIPKA NAHORU
            Console.WriteLine("ŠIPKA NAHORU:");
            // Špička
            for (int i = 0; i < vyska / 2 + 1; i++)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i + 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            // Tělo šipky
            for (int i = 0; i < vyska / 2; i++)
            {
                // Mezery
                for (int j = 0; j < vyska / 4; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < vyska / 2; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 14: ŠIPKA DOLŮ
            Console.WriteLine("ŠIPKA DOLŮ:");
            // Tělo šipky
            for (int i = 0; i < vyska / 2; i++)
            {
                // Mezery
                for (int j = 0; j < vyska / 4; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < vyska / 2; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            // Špička
            for (int i = vyska / 2; i >= 0; i--)
            {
                // Mezery
                for (int j = 0; j < vyska / 2 - i; j++)
                {
                    Console.Write("  ");
                }
                // Hvězdičky
                for (int j = 0; j < 2 * i + 1; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 15: PÍSMENO X
            Console.WriteLine("PÍSMENO X:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    // Hlavní diagonála nebo vedlejší diagonála
                    if (i == j || i + j == sirka - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 16: PÍSMENO Z
            Console.WriteLine("PÍSMENO Z:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    // První řádek, poslední řádek, nebo vedlejší diagonála
                    if (i == 0 || i == vyska - 1 || i + j == sirka - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 17: SCHODY NAHORU
            Console.WriteLine("SCHODY NAHORU:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    if (j >= i)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 18: SCHODY DOLŮ
            Console.WriteLine("SCHODY DOLŮ:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    if (j <= i)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 19: PRÁZDNÝ DIAMANT
            Console.WriteLine("PRÁZDNÝ DIAMANT:");
            // Horní polovina
            for (int i = 0; i < vyska / 2 + 1; i++)
            {
                for (int j = 0; j < vyska; j++)
                {
                    if (j == vyska / 2 - i || j == vyska / 2 + i)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            // Dolní polovina
            for (int i = vyska / 2 - 1; i >= 0; i--)
            {
                for (int j = 0; j < vyska; j++)
                {
                    if (j == vyska / 2 - i || j == vyska / 2 + i)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // VARIANTA 20: ŠACHOVNICE
            Console.WriteLine("ŠACHOVNICE:");
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    if ((i + j) % 2 == 0)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}

/*
 * ============================================
 * TAHÁK - KLÍČOVÉ KONCEPTY PRO TEST
 * ============================================
 *
 * 1. GENEROVÁNÍ NÁHODNÝCH ČÍSEL:
 *    Random rnd = new Random();
 *    int cislo = rnd.Next(dm, hm + 1);  // +1 protože Next je exclusive na horní mezi
 *
 * 2. MAXIMUM A MINIMUM:
 *    int max = cisla.Max();
 *    int min = cisla.Min();
 *
 * 3. ŘAZENÍ POLE - 4 ALGORITMY:
 *
 *    a) BUBBLE SORT (Bublinkové řazení):
 *       - Porovnává sousední prvky a prohazuje je
 *       - Největší "probublá" na konec
 *       for (int i = 0; i < pole.Length - 1; i++)
 *           for (int j = 0; j < pole.Length - 1 - i; j++)
 *               if (pole[j] > pole[j + 1])
 *                   // swap
 *
 *    b) SELECTION SORT (Řazení výběrem):
 *       - Najde minimum v neseřazené části
 *       - Přesune ho na začátek seřazené části
 *       for (int i = 0; i < pole.Length - 1; i++)
 *       {
 *           int minIndex = i;
 *           for (int j = i + 1; j < pole.Length; j++)
 *               if (pole[j] < pole[minIndex])
 *                   minIndex = j;
 *           // swap pole[i] s pole[minIndex]
 *       }
 *
 *    c) INSERTION SORT (Řazení vkládáním):
 *       - Vkládá prvky na správné místo v seřazené části
 *       - Jako když řadíš karty v ruce
 *       for (int i = 1; i < pole.Length; i++)
 *       {
 *           int klic = pole[i];
 *           int j = i - 1;
 *           while (j >= 0 && pole[j] > klic)
 *           {
 *               pole[j + 1] = pole[j];
 *               j--;
 *           }
 *           pole[j + 1] = klic;
 *       }
 *
 *    d) SHAKER SORT (Koktejlové řazení):
 *       - Vylepšený Bubble Sort
 *       - Řadí střídavě zleva doprava a zprava doleva
 *       while (swapped)
 *       {
 *           // Projdi zleva doprava
 *           // Projdi zprava doleva
 *       }
 *
 * 4. MEDIÁN:
 *    - Seřaď pole
 *    - Sudý počet: průměr dvou prostředních
 *    - Lichý počet: prostřední prvek
 *
 * 5. MODUS (nejčastější hodnota):
 *    - Spočítej kolikrát se vyskytuje každá hodnota
 *    - Vyber tu s největším počtem výskytů
 *
 * 6. BINÁRNÍ PŘEVOD:
 *    string binary = Convert.ToString(cislo, 2);
 *    // Nebo vlastní algoritmus: while (cislo > 0) { cislo % 2; cislo / 2; }
 *
 * 7. KRESLENÍ OBRAZCŮ - ZÁKLADNÍ VZORCE:
 *    - Obdélník: for (i) for (j) Console.Write("* ");
 *    - Prázdný obdélník: if (i==0 || i==konec || j==0 || j==konec)
 *    - Trojúhelník: for (i) for (j <= i)
 *    - Kříž: if (j == sirka/2 || i == vyska/2)
 *    - Diagonála: if (i == j) nebo if (i + j == sirka - 1)
 *    - Šachovnice: if ((i + j) % 2 == 0)
 *
 * 8. DŮLEŽITÉ TIPY:
 *    - Pozor na indexování od 0
 *    - Random.Next(min, max) je EXCLUSIVE na max (musíš dát +1)
 *    - Pro seřazení pole můžeš použít Array.Sort(pole) nebo vlastní algoritmus
 *    - Medián = prostřední hodnota SEŘAZENÉHO pole
 *    - Pro obrazce - vždy mysli na řádky (i) a sloupce (j)
 *    - Console.Write vs Console.WriteLine (Write nepřechází na nový řádek)
 *
 * 9. CO MŮŽE BÝT V TESTU:
 *    - Generuj n čísel mezi dm a hm
 *    - Najdi maximum/minimum a kolikrát se vyskytuje
 *    - Seřaď pole (Bubble/Selection/Insertion/Shaker Sort)
 *    - Najdi medián
 *    - Najdi modus (nejčastější hodnotu)
 *    - Převeď nějaké číslo do binární soustavy
 *    - Nakresli obrazec podle zadání (může být jakýkoli z variant výše)
 *    - Výška a šířka obrazce bude odvozená od statistik (medián, 3. největší, ...)
 *
 * 10. RYCHLÁ REFERENCE - ŘADÍCÍ ALGORITMY:
 *     Bubble Sort    = Porovnej a prohoď sousedy, největší probublá nahoru
 *     Selection Sort = Najdi minimum, dej ho na začátek
 *     Insertion Sort = Vlož prvek na správné místo (jako karty)
 *     Shaker Sort    = Bubble Sort tam a zpátky
 */
