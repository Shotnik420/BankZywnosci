using BankZywnosci.DTOs;

namespace BankZywnosci.Services.Interfaces;

public interface IDoborAsortymentuService
{
    /// <summary>
    /// Symuluje dobór produktów ze stanu magazynowego dla podanej kategorii i ilości (algorytm FEFO).
    /// </summary>
    Task<WynikDoboruDto> DobierzProduktyAsync(string kategoria, int zadanaIlosc);

    /// <summary>
    /// Dobiera produkty algorytmem FEFO i rezerwuje (odejmuje) je ze stanu magazynowego.
    /// </summary>
    Task<WynikDoboruDto> ZarezerwujZeStanuAsync(string kategoria, int zadanaIlosc);
}
