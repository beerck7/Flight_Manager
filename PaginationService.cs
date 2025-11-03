using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;

public static class PaginationService
{
    public static void DisplayPaginated<T>(List<T> items, string title, Action<Table, T> addRow, int pageSize = 10)
    {
        if (!items.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak danych do wyświetlenia.[/]");
            WaitForKey();
            return;
        }

        int currentPage = 0;
        int totalPages = (int)Math.Ceiling((double)items.Count / pageSize);

        while (true)
        {
            Console.Clear();
            var pageItems = items.Skip(currentPage * pageSize).Take(pageSize).ToList();

            // Nagłówek
            var header = new Panel($"[yellow]{title}[/]\n[grey]Strona {currentPage + 1} z {totalPages}[/]");
            header.Border = BoxBorder.Rounded;
            AnsiConsole.Write(header);

            // Tabela - TWORZYMY JĄ ZA KAŻDYM RAZEM
            var table = CreateTable<T>();
            foreach (var item in pageItems)
            {
                addRow(table, item);
            }
            AnsiConsole.Write(table);

            // Informacja o liczbie elementów
            AnsiConsole.MarkupLine($"[grey]Wyświetlono {pageItems.Count} z {items.Count} elementów[/]");

            // Nawigacja
            if (totalPages > 1)
            {
                var navigationInfo = new Panel(
                    $"[grey]Nawigacja:[/] [blue]←[/] poprzednia | [blue]→[/] następna | [green]G[/] pierwsza | [green]O[/] ostatnia | [red]ESC[/] wyjście");
                navigationInfo.Border = BoxBorder.None;
                AnsiConsole.Write(navigationInfo);

                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.RightArrow:
                        if (currentPage < totalPages - 1)
                            currentPage++;
                        break;
                    case ConsoleKey.LeftArrow:
                        if (currentPage > 0)
                            currentPage--;
                        break;
                    case ConsoleKey.G:
                        currentPage = 0;
                        break;
                    case ConsoleKey.O:
                        currentPage = totalPages - 1;
                        break;
                    case ConsoleKey.Escape:
                        return;
                }
            }
            else
            {
                AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby wrócić...[/]");
                Console.ReadKey(true);
                break;
            }
        }
    }

    private static Table CreateTable<T>()
    {
        var table = new Table();
        table.Border = TableBorder.Rounded;

        // Automatyczne dodawanie kolumn w zależności od typu
        if (typeof(T) == typeof(Flight))
        {
            table.AddColumn(new TableColumn("[blue]Numer[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Wylot[/]"));
            table.AddColumn(new TableColumn("[blue]Przylot[/]"));
            table.AddColumn(new TableColumn("[blue]Odlot[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Przylot[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Miejsca[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Status[/]").Centered());
        }
        else if (typeof(T) == typeof(Passenger))
        {
            table.AddColumn(new TableColumn("[blue]Imię i nazwisko[/]"));
            table.AddColumn(new TableColumn("[blue]Nr paszportu[/]").Centered());
        }
        else if (typeof(T) == typeof(Reservation))
        {
            table.AddColumn(new TableColumn("[blue]Lot[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Pasażer[/]"));
            table.AddColumn(new TableColumn("[blue]Paszport[/]").Centered());
            table.AddColumn(new TableColumn("[blue]Czas rezerwacji[/]").Centered());
        }
        else
        {
            // DLA NIESTANDARDOWYCH TYPÓW - domyślnie 2 kolumny
            table.AddColumn(new TableColumn("[blue]Element[/]"));
            table.AddColumn(new TableColumn("[blue]Wartość[/]"));
        }

        return table;
    }

    private static void WaitForKey()
    {
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
        Console.ReadKey(true);
    }
}