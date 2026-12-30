import { ApiError } from '@/api/client';

export type TypOperacjiRaportu = 'Wszystkie' | 'Przyjęcie' | 'Wydanie';

export interface FiltrRaportuPrzeplywu {
  od: string;
  do: string;
  kategoria: string;
  typOperacji: TypOperacjiRaportu;
}

export interface PobranyPlikRaportu {
  blob: Blob;
  nazwaPliku: string;
}

function wyciagnijNazwePliku(header: string | null, fallback: string): string {
  if (!header) return fallback;

  const utf8Match = header.match(/filename\*=UTF-8''([^;]+)/i);
  if (utf8Match?.[1]) {
    try {
      return decodeURIComponent(utf8Match[1].trim());
    } catch {
      // fallback poniżej
    }
  }

  const simpleMatch = header.match(/filename="?([^";]+)"?/i);
  if (simpleMatch?.[1]) {
    return simpleMatch[1].trim();
  }

  return fallback;
}

export async function pobierzRaportPrzeplywuCsv(
  filtr: FiltrRaportuPrzeplywu,
): Promise<PobranyPlikRaportu> {
  const params = new URLSearchParams();
  if (filtr.od) params.set('od', filtr.od);
  if (filtr.do) params.set('do', filtr.do);
  if (filtr.kategoria) params.set('kategoria', filtr.kategoria);
  if (filtr.typOperacji && filtr.typOperacji !== 'Wszystkie') {
    params.set('typOperacji', filtr.typOperacji);
  }

  const res = await fetch(`/api/raporty/przeplyw-towarow/csv?${params.toString()}`, {
    credentials: 'same-origin',
  });

  if (!res.ok) {
    if (res.status === 401) {
      throw new ApiError('Sesja wygasła. Zaloguj się ponownie.', 401);
    }
    if (res.status === 403) {
      throw new ApiError('Brak uprawnień. Raport jest dostępny wyłącznie dla Koordynatora.', 403);
    }

    let message = 'Nie udało się wygenerować raportu CSV.';
    try {
      const data = (await res.json()) as { error?: string };
      if (data.error) message = data.error;
    } catch {
      // pozostaw domyślny komunikat
    }
    throw new ApiError(message, res.status);
  }

  const fallbackName = `raport-przeplywu-towarow_${filtr.od}_do_${filtr.do}.csv`;
  const nazwaPliku = wyciagnijNazwePliku(res.headers.get('Content-Disposition'), fallbackName);
  const blob = await res.blob();

  return { blob, nazwaPliku };
}

