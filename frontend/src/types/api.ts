export type RolaUzytkownika = 'Koordynator' | 'Magazynier' | 'Organizacja';

export const StanRealizacji = {
  Zlozone: 0,
  Zaakceptowane: 1,
  DoOdbioru: 2,
  Odrzucone: 3,
  Zrealizowane: 4,
} as const;

export type StanRealizacjiValue = (typeof StanRealizacji)[keyof typeof StanRealizacji];

export const STANY_TEKST: Record<StanRealizacjiValue, string> = {
  [StanRealizacji.Zlozone]: 'Złożone',
  [StanRealizacji.Zaakceptowane]: 'Zaakceptowane (w realizacji)',
  [StanRealizacji.DoOdbioru]: 'Do odbioru',
  [StanRealizacji.Odrzucone]: 'Odrzucone',
  [StanRealizacji.Zrealizowane]: 'Zrealizowane',
};

export interface LoginDto {
  login: string;
  haslo: string;
}

export type StatusKontaValue = 'Oczekujace' | 'Aktywne' | 'Odrzucone';

export interface RegisterDto {
  nazwaOrganizacji: string;
  login: string;
  email: string;
  haslo: string;
}

export interface RegisterResponseDto {
  login: string;
  nazwaOrganizacji: string;
  statusKonta: StatusKontaValue;
  message: string;
}

export interface WniosekRejestracjiDto {
  login: string;
  nazwaOrganizacji: string;
  email: string | null;
  statusKonta: StatusKontaValue;
  dataRejestracji: string | null;
  dataDecyzji: string | null;
  decyzjaPrzez: string | null;
  powodOdrzucenia: string | null;
}

export interface OdrzucenieWnioskuDto {
  powod: string | null;
}

export interface PasswordResetRequestDto {
  loginLubEmail: string;
}

export interface PasswordResetRequestResponseDto {
  message: string;
  devResetToken?: string | null;
}

export interface PasswordResetConfirmDto {
  token: string;
  noweHaslo: string;
}

export interface MessageResponseDto {
  message: string;
}

export interface UserInfoDto {
  login: string;
  rola: RolaUzytkownika;
  nazwaOrganizacji: string;
}

export interface MagazynierDto {
  login: string;
  nazwa: string;
}

export interface KontoUzytkownikaDto {
  login: string;
  nazwaOrganizacji: string;
  rola: RolaUzytkownika;
}

export interface EdycjaKontaDto {
  login: string;
  nazwaOrganizacji: string;
  rola: RolaUzytkownika;
  haslo: string | null;
}

export interface KategoriaDto {
  id: string;
  nazwa: string;
  opis: string;
  dostepnaIlosc: number;
  liczbaProduktow: number;
}

export interface ProduktDto {
  id: string;
  nazwa: string;
  kategoria: string;
  iloscNaStanie: number;
  dataWaznosci: string | null;
}

export interface PrzyjecieDaruDto {
  nazwa: string;
  kategoria: string;
  ilosc: number;
  dataWaznosci: string | null;
}

export interface PozycjaDoboruDto {
  produktId: string;
  nazwaProduktu: string;
  ilosc: number;
  dataWaznosci: string | null;
}

export interface WynikDoboruDto {
  kategoria: string;
  zadanaIlosc: number;
  lacznieDobrano: number;
  brakujacaIlosc: number;
  pelnePokrycie: boolean;
  podsumowanie: string;
  dobraneProdukty: PozycjaDoboruDto[];
}

export interface PodgladDoboruDto {
  kategoria: string;
  ilosc: number;
}

export interface NoweZapotrzebowanieDto {
  kategoria: string;
  ilosc: number;
}

export interface EdycjaZapotrzebowaniaDto {
  kategoria: string;
  ilosc: number;
  komentarzKoordynatora: string | null;
}

export interface AkceptacjaZapotrzebowaniaDto {
  magazynierLogin: string;
  komentarzKoordynatora: string | null;
}

export interface OdrzucenieZapotrzebowaniaDto {
  powod: string | null;
}

export interface ZmianaStanuDto {
  stanRealizacji: StanRealizacjiValue;
  komentarz: string | null;
}

export interface ZapotrzebowanieDto {
  id: string;
  odbiorca: string;
  kategoria: string;
  nazwaProduktu: string;
  ilosc: number;
  lacznieDobrano: number;
  podsumowanieDoboru: string | null;
  dobraneProdukty: PozycjaDoboruDto[];
  stanRealizacji: StanRealizacjiValue;
  przypisanyMagazynier: string | null;
  przypisanyMagazynierNazwa: string | null;
  komentarzKoordynatora: string | null;
  dataUtworzenia: string;
  dataAktualizacji: string | null;
}

export interface PowiadomienieDto {
  id: string;
  zapotrzebowanieId: string;
  typ: 'Edycja' | 'ZmianaStatusu' | string;
  tresc: string;
  przeczytane: boolean;
  dataUtworzenia: string;
}
