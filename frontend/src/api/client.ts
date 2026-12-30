import type {
  AkceptacjaZapotrzebowaniaDto,
  EdycjaKontaDto,
  EdycjaZapotrzebowaniaDto,
  KategoriaDto,
  KontoUzytkownikaDto,
  LoginDto,
  MagazynierDto,
  MessageResponseDto,
  NoweZapotrzebowanieDto,
  OdrzucenieWnioskuDto,
  OdrzucenieZapotrzebowaniaDto,
  PasswordResetConfirmDto,
  PasswordResetRequestDto,
  PasswordResetRequestResponseDto,
  PodgladDoboruDto,
  PowiadomienieDto,
  ProduktDto,
  PrzyjecieDaruDto,
  RegisterDto,
  RegisterResponseDto,
  UserInfoDto,
  WniosekRejestracjiDto,
  WynikDoboruDto,
  ZapotrzebowanieDto,
  ZmianaStanuDto,
} from '@/types/api';

export interface AnulowanieZapotrzebowaniaDto {
  powod?: string | null;
}

export class ApiError extends Error {
  status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

async function parseError(res: Response, fallback: string): Promise<string> {
  try {
    const data = (await res.json()) as { error?: string };
    return data.error || fallback;
  } catch {
    return fallback;
  }
}

async function requestJson<T>(
  url: string,
  options: RequestInit = {},
  fallbackError = 'Wystąpił błąd komunikacji z serwerem.',
): Promise<T> {
  const res = await fetch(url, {
    credentials: 'same-origin',
    ...options,
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...options.headers,
    },
  });

  if (!res.ok) {
    throw new ApiError(await parseError(res, fallbackError), res.status);
  }

  return (await res.json()) as T;
}

async function requestVoid(
  url: string,
  options: RequestInit = {},
  fallbackError = 'Operacja nie powiodła się.',
): Promise<void> {
  const res = await fetch(url, {
    credentials: 'same-origin',
    ...options,
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...options.headers,
    },
  });

  if (!res.ok) {
    throw new ApiError(await parseError(res, fallbackError), res.status);
  }
}

export const api = {
  async getMe(): Promise<UserInfoDto | null> {
    const res = await fetch('/api/me', { credentials: 'same-origin' });
    if (!res.ok) return null;
    return (await res.json()) as UserInfoDto;
  },

  login(dto: LoginDto): Promise<UserInfoDto> {
    return requestJson<UserInfoDto>(
      '/api/login',
      { method: 'POST', body: JSON.stringify(dto) },
      'Błędny login lub hasło.',
    );
  },

  register(dto: RegisterDto): Promise<RegisterResponseDto> {
    return requestJson<RegisterResponseDto>(
      '/api/register',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się wysłać wniosku o utworzenie konta.',
    );
  },

  getWnioskiRejestracji(): Promise<WniosekRejestracjiDto[]> {
    return requestJson<WniosekRejestracjiDto[]>('/api/wnioski-rejestracji');
  },

  akceptujWniosekRejestracji(login: string): Promise<WniosekRejestracjiDto> {
    return requestJson<WniosekRejestracjiDto>(
      `/api/wnioski-rejestracji/${encodeURIComponent(login)}/akceptuj`,
      { method: 'POST' },
      'Nie udało się zaakceptować wniosku.',
    );
  },

  odrzucWniosekRejestracji(
    login: string,
    dto: OdrzucenieWnioskuDto,
  ): Promise<WniosekRejestracjiDto> {
    return requestJson<WniosekRejestracjiDto>(
      `/api/wnioski-rejestracji/${encodeURIComponent(login)}/odrzuc`,
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się odrzucić wniosku.',
    );
  },

  requestPasswordReset(dto: PasswordResetRequestDto): Promise<PasswordResetRequestResponseDto> {
    return requestJson<PasswordResetRequestResponseDto>(
      '/api/password-reset/request',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się wygenerować kodu resetowania hasła.',
    );
  },

  confirmPasswordReset(dto: PasswordResetConfirmDto): Promise<MessageResponseDto> {
    return requestJson<MessageResponseDto>(
      '/api/password-reset/confirm',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się zresetować hasła.',
    );
  },

  logout(): Promise<void> {
    return requestVoid('/api/logout', { method: 'POST' }, 'Nie udało się wylogować.');
  },

  getKategorie(): Promise<KategoriaDto[]> {
    return requestJson<KategoriaDto[]>('/api/kategorie');
  },

  getProdukty(): Promise<ProduktDto[]> {
    return requestJson<ProduktDto[]>('/api/produkty');
  },

  przyjmijDar(dto: PrzyjecieDaruDto): Promise<ProduktDto> {
    return requestJson<ProduktDto>(
      '/api/produkty/przyjecie',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się przyjąć daru na stan.',
    );
  },

  getZapotrzebowania(): Promise<ZapotrzebowanieDto[]> {
    return requestJson<ZapotrzebowanieDto[]>('/api/zapotrzebowania');
  },

  getMagazynierzy(): Promise<MagazynierDto[]> {
    return requestJson<MagazynierDto[]>('/api/uzytkownicy/magazynierzy');
  },

  getKonta(): Promise<KontoUzytkownikaDto[]> {
    return requestJson<KontoUzytkownikaDto[]>('/api/uzytkownicy');
  },

  edytujKonto(login: string, dto: EdycjaKontaDto): Promise<KontoUzytkownikaDto> {
    return requestJson<KontoUzytkownikaDto>(
      `/api/uzytkownicy/${encodeURIComponent(login)}`,
      { method: 'PUT', body: JSON.stringify(dto) },
      'Nie udało się zapisać konta.',
    );
  },

  utworzKontoOrganizacji(): Promise<KontoUzytkownikaDto> {
    return requestJson<KontoUzytkownikaDto>(
      '/api/uzytkownicy/nowe-konto-organizacji',
      { method: 'POST' },
      'Nie udało się utworzyć konta organizacji.',
    );
  },

  usunKonto(login: string): Promise<void> {
    return requestVoid(
      `/api/uzytkownicy/${encodeURIComponent(login)}`,
      { method: 'DELETE' },
      'Nie udało się usunąć konta.',
    );
  },

  getPowiadomienia(): Promise<PowiadomienieDto[]> {
    return requestJson<PowiadomienieDto[]>('/api/powiadomienia');
  },

  podgladDoboru(dto: PodgladDoboruDto): Promise<WynikDoboruDto> {
    return requestJson<WynikDoboruDto>(
      '/api/zapotrzebowania/podglad-doboru',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się przeliczyć doboru FEFO.',
    );
  },

  utworzZapotrzebowanie(dto: NoweZapotrzebowanieDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      '/api/zapotrzebowania',
      { method: 'POST', body: JSON.stringify(dto) },
      'Nie udało się złożyć zapotrzebowania.',
    );
  },

  akceptujZapotrzebowanie(id: string, dto: AkceptacjaZapotrzebowaniaDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      `/api/zapotrzebowania/${id}/akceptuj`,
      { method: 'POST', body: JSON.stringify(dto) },
      'Błąd podczas akceptacji zapotrzebowania.',
    );
  },

  edytujZapotrzebowanie(id: string, dto: EdycjaZapotrzebowaniaDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      `/api/zapotrzebowania/${id}`,
      { method: 'PUT', body: JSON.stringify(dto) },
      'Błąd podczas edycji zapotrzebowania.',
    );
  },

  odrzucZapotrzebowanie(id: string, dto: OdrzucenieZapotrzebowaniaDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      `/api/zapotrzebowania/${id}/odrzuc`,
      { method: 'POST', body: JSON.stringify(dto) },
      'Błąd podczas odrzucania zapotrzebowania.',
    );
  },

  zmienStanZapotrzebowania(id: string, dto: ZmianaStanuDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      `/api/zapotrzebowania/${id}/stan`,
      { method: 'PATCH', body: JSON.stringify(dto) },
      'Nie udało się zmienić statusu.',
    );
  },

  oznaczPowiadomieniePrzeczytane(id: string): Promise<void> {
    return requestVoid(
      `/api/powiadomienia/${id}`,
      { method: 'DELETE' },
      'Nie udało się usunąć powiadomienia.',
    );
  },

  oznaczWszystkiePowiadomieniaPrzeczytane(): Promise<void> {
    return requestVoid(
      '/api/powiadomienia',
      { method: 'DELETE' },
      'Nie udało się usunąć powiadomień.',
    );
  },
  anulujZapotrzebowanie(id: string, dto: AnulowanieZapotrzebowaniaDto): Promise<ZapotrzebowanieDto> {
    return requestJson<ZapotrzebowanieDto>(
      `/api/zapotrzebowania/${id}/anuluj`,
      { method: 'POST', body: JSON.stringify(dto) },
      'Błąd podczas anulowania zapotrzebowania.',
    );
  },
};
