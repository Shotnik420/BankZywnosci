<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { api, ApiError } from '@/api/client';
import {
  STANY_TEKST,
  type AkceptacjaZapotrzebowaniaDto,
  type EdycjaKontaDto,
  type EdycjaZapotrzebowaniaDto,
  type KategoriaDto,
  type KontoUzytkownikaDto,
  type LoginDto,
  type MagazynierDto,
  type NoweZapotrzebowanieDto,
  type OdrzucenieZapotrzebowaniaDto,
  type PowiadomienieDto,
  type ProduktDto,
  type PrzyjecieDaruDto,
  type StanRealizacjiValue,
  type UserInfoDto,
  type WniosekRejestracjiDto,
  type WynikDoboruDto,
  type ZapotrzebowanieDto,
} from '@/types/api';

import UtylizacjeCard from '@/components/UtylizacjeCard.vue';
import LoginView from '@/components/LoginView.vue';
import PasswordResetModal from '@/components/PasswordResetModal.vue';
import CreateAccountModal from '@/components/CreateAccountModal.vue';
import TopBar from '@/components/TopBar.vue';
import NotificationsCard from '@/components/NotificationsCard.vue';
import NewRequestCard from '@/components/NewRequestCard.vue';
import DonationIntakeCard from '@/components/DonationIntakeCard.vue';
import FlowReportCard from '@/components/FlowReportCard.vue';
import RequestsTableCard from '@/components/RequestsTableCard.vue';
import InventoryCard from '@/components/InventoryCard.vue';
import RegistrationRequestsCard from '@/components/RegistrationRequestsCard.vue';
import AcceptRequestModal from '@/components/AcceptRequestModal.vue';
import EditRequestModal from '@/components/EditRequestModal.vue';
import RejectRequestModal from '@/components/RejectRequestModal.vue';
import AccountsManagementCard from '@/components/AccountsManagementCard.vue';

const user = ref<UserInfoDto | null>(null);
const bladLogowania = ref('');
const bladAkcji = ref('');
const komunikat = ref('');

const kategorie = ref<KategoriaDto[]>([]);
const produkty = ref<ProduktDto[]>([]);
const zapotrzebowania = ref<ZapotrzebowanieDto[]>([]);
const magazynierzy = ref<MagazynierDto[]>([]);
const wnioskiRejestracji = ref<WniosekRejestracjiDto[]>([]);
const zakladkaKoordynatora = ref<'zapotrzebowania' | 'wnioski'>('zapotrzebowania');
const konta = ref<KontoUzytkownikaDto[]>([]);
const wybraneKontoLogin = ref('');
const powiadomienia = ref<PowiadomienieDto[]>([]);
const liczbaOczekujacychWnioskow = computed(
  () => wnioskiRejestracji.value.filter((w) => w.statusKonta === 'Oczekujace').length,
);
const podgladDoboru = ref<WynikDoboruDto | null>(null);
const ostatniPodgladPayload = ref<NoweZapotrzebowanieDto | null>(null);

const modalPrzypomnieniaOtwarty = ref(false);
const modalRejestracjiOtwarty = ref(false);
const poczatkowyLoginDoResetu = ref('');
const modalAkceptacji = ref<ZapotrzebowanieDto | null>(null);
const modalEdycji = ref<ZapotrzebowanieDto | null>(null);
const modalOdrzucenia = ref<ZapotrzebowanieDto | null>(null);

function opisBledu(err: unknown, fallback: string): string {
  if (err instanceof ApiError) return err.message;
  if (err instanceof Error) return err.message;
  return fallback;
}

async function pobierzPodgladDoboru(payload: NoweZapotrzebowanieDto) {
  ostatniPodgladPayload.value = payload;
  if (!payload.kategoria || payload.ilosc < 1) {
    podgladDoboru.value = null;
    return;
  }
  try {
    podgladDoboru.value = await api.podgladDoboru(payload);
  } catch {
    podgladDoboru.value = null;
  }
}

async function zaladujDane() {
  bladAkcji.value = '';
  try {
    const [kat, prod, zap] = await Promise.all([
      api.getKategorie(),
      api.getProdukty(),
      api.getZapotrzebowania(),
    ]);

    kategorie.value = kat;
    produkty.value = prod;
    zapotrzebowania.value = zap;

    if (user.value?.rola === 'Koordynator') {
      const [mag, wnioski, kontaResponse] = await Promise.all([
        api.getMagazynierzy(),
        api.getWnioskiRejestracji(),
        api.getKonta(),
      ]);
      magazynierzy.value = mag;
      wnioskiRejestracji.value = wnioski;
      konta.value = kontaResponse;
    } else if (user.value?.rola === 'Organizacja') {
      powiadomienia.value = await api.getPowiadomienia();
      const target =
        ostatniPodgladPayload.value ??
        (kat.length > 0 ? { kategoria: kat[0].nazwa, ilosc: 25 } : null);
      if (target) {
        await pobierzPodgladDoboru(target);
      }
    }
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się załadować danych.');
  }
}

async function sprawdzSesje() {
  const me = await api.getMe();
  if (me) {
    user.value = me;
    await zaladujDane();
  }
}

async function zaloguj(payload: LoginDto) {
  bladLogowania.value = '';
  komunikat.value = '';
  try {
    user.value = await api.login(payload);
    await zaladujDane();
  } catch (err) {
    bladLogowania.value = opisBledu(err, 'Błędny login lub hasło.');
  }
}

async function wyloguj() {
  await api.logout();
  user.value = null;
  zapotrzebowania.value = [];
  powiadomienia.value = [];
  magazynierzy.value = [];
  wnioskiRejestracji.value = [];
  zakladkaKoordynatora.value = 'zapotrzebowania';
  konta.value = [];
  podgladDoboru.value = null;
  ostatniPodgladPayload.value = null;
  komunikat.value = '';
  bladAkcji.value = '';
}

function otworzPrzypomnienie(initialLogin: string) {
  poczatkowyLoginDoResetu.value = initialLogin;
  modalPrzypomnieniaOtwarty.value = true;
}

async function zlozZapotrzebowanie(payload: NoweZapotrzebowanieDto) {
  bladAkcji.value = '';
  try {
    const utworzone = await api.utworzZapotrzebowanie(payload);
    komunikat.value = `Zapotrzebowanie złożone! ${utworzone.podsumowanieDoboru || ''}`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się złożyć zapotrzebowania.');
  }
}

async function anulujZapotrzebowanie(item: ZapotrzebowanieDto) {
  bladAkcji.value = '';
  const powod = window.prompt('Opcjonalny powód anulowania zapotrzebowania:');
  if (powod === null) return; // kliknięto Anuluj w okienku

  try {
    await api.anulujZapotrzebowanie(item.id, { powod: powod.trim() || null });
    komunikat.value = 'Zapotrzebowanie zostało anulowane.';
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Błąd podczas anulowania zapotrzebowania.');
  }
}

async function przyjmijDar(payload: PrzyjecieDaruDto, onSuccess: () => void) {
  bladAkcji.value = '';
  try {
    const zapisany = await api.przyjmijDar(payload);
    komunikat.value = `Przyjęto dar: ${zapisany.nazwa} (kategoria: ${zapisany.kategoria}, aktualny stan partii: ${zapisany.iloscNaStanie} szt.).`;
    onSuccess();
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się przyjąć daru na stan.');
  }
}

async function zatwierdzAkceptacje(id: string, payload: AkceptacjaZapotrzebowaniaDto) {
  bladAkcji.value = '';
  try {
    await api.akceptujZapotrzebowanie(id, payload);
    modalAkceptacji.value = null;
    komunikat.value =
      'Zapotrzebowanie zaakceptowane! Produkty zostały zdjęte ze stanu (FEFO), przypisano magazyniera i wysłano powiadomienie.';
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Błąd podczas akceptacji zapotrzebowania.');
  }
}

async function zapiszEdycje(id: string, payload: EdycjaZapotrzebowaniaDto) {
  bladAkcji.value = '';
  try {
    await api.edytujZapotrzebowanie(id, payload);
    modalEdycji.value = null;
    komunikat.value =
      'Zapotrzebowanie zaktualizowane, algorytm FEFO przeliczył dobór i wysłano powiadomienie.';
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Błąd podczas edycji zapotrzebowania.');
  }
}

async function zatwierdzOdrzucenie(id: string, payload: OdrzucenieZapotrzebowaniaDto) {
  bladAkcji.value = '';
  try {
    await api.odrzucZapotrzebowanie(id, payload);
    modalOdrzucenia.value = null;
    komunikat.value = 'Zapotrzebowanie zostało odrzucone. Powiadomienie wysłano do organizacji.';
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Błąd podczas odrzucania zapotrzebowania.');
  }
}

async function zapiszKonto(login: string, payload: EdycjaKontaDto) {
  bladAkcji.value = '';
  try {
    const zapisaneKonto = await api.edytujKonto(login, payload);
    wybraneKontoLogin.value = zapisaneKonto.login;
    if (user.value?.login === login) {
      user.value = {
        login: zapisaneKonto.login,
        rola: zapisaneKonto.rola,
        nazwaOrganizacji: zapisaneKonto.nazwaOrganizacji,
      };
    }
    komunikat.value = `Zapisano konto „${zapisaneKonto.login}”.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się zapisać konta.');
  }
}

async function dodajKontoOrganizacji() {
  bladAkcji.value = '';
  try {
    const konto = await api.utworzKontoOrganizacji();
    wybraneKontoLogin.value = konto.login;
    komunikat.value = `Dodano konto organizacji „${konto.login}”.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się utworzyć konta organizacji.');
  }
}

async function usunKonto(login: string) {
  bladAkcji.value = '';
  try {
    await api.usunKonto(login);
    komunikat.value = `Usunięto konto „${login}”. Historia zapotrzebowań pozostała w systemie.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się usunąć konta.');
  }
}

async function zmienStan(id: string, stanRealizacji: StanRealizacjiValue) {
  bladAkcji.value = '';
  try {
    await api.zmienStanZapotrzebowania(id, { stanRealizacji, komentarz: null });
    komunikat.value = `Status zaktualizowany na "${STANY_TEKST[stanRealizacji]}". Powiadomienie wysłano do organizacji.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się zmienić statusu.');
  }
}

const usuwanePowiadomienia = new Set<string>();

async function oznaczPrzeczytane(id: string) {
  if (usuwanePowiadomienia.has(id)) return;
  usuwanePowiadomienia.add(id);
  bladAkcji.value = '';
  try {
    await api.oznaczPowiadomieniePrzeczytane(id);
    powiadomienia.value = powiadomienia.value.filter((n) => n.id !== id);
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się usunąć powiadomienia.');
  } finally {
    usuwanePowiadomienia.delete(id);
  }
}

async function oznaczWszystkiePrzeczytane() {
  bladAkcji.value = '';
  try {
    await api.oznaczWszystkiePowiadomieniaPrzeczytane();
    powiadomienia.value = [];
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się usunąć powiadomień.');
  }
}

async function akceptujWniosek(login: string) {
  bladAkcji.value = '';
  try {
    await api.akceptujWniosekRejestracji(login);
    komunikat.value = `Konto organizacji "${login}" zostało zaakceptowane. Organizacja może się teraz zalogować.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się zaakceptować wniosku rejestracyjnego.');
  }
}

async function odrzucWniosek(login: string, powod: string | null) {
  bladAkcji.value = '';
  try {
    await api.odrzucWniosekRejestracji(login, { powod });
    komunikat.value = `Wniosek rejestracyjny dla "${login}" został odrzucony.`;
    await zaladujDane();
  } catch (err) {
    bladAkcji.value = opisBledu(err, 'Nie udało się odrzucić wniosku rejestracyjnego.');
  }
}

onMounted(sprawdzSesje);
</script>

<template>
  <!-- EKRAN LOGOWANIA -->
  <LoginView
    v-if="!user"
    :blad-logowania="bladLogowania"
    @login="zaloguj"
    @open-reset="otworzPrzypomnienie"
    @open-register="modalRejestracjiOtwarty = true"
  />

  <!-- PANEL PO ZALOGOWANIU -->
  <div v-else>
    <TopBar :user="user" @refresh="zaladujDane" @logout="wyloguj" />

    <div v-if="komunikat" class="toast">
      <span>{{ komunikat }}</span>
      <button type="button" class="btn-sm btn-outline" @click="komunikat = ''">Zamknij</button>
    </div>

    <p v-if="bladAkcji" class="error" style="margin-bottom: 14px">{{ bladAkcji }}</p>

    <div v-if="user.rola === 'Koordynator'" class="tabs-bar">
      <button
        type="button"
        :class="['tab-btn', { active: zakladkaKoordynatora === 'zapotrzebowania' }]"
        @click="zakladkaKoordynatora = 'zapotrzebowania'"
      >
        Zapotrzebowania i magazyn
      </button>
      <button
        type="button"
        :class="['tab-btn', { active: zakladkaKoordynatora === 'wnioski' }]"
        @click="zakladkaKoordynatora = 'wnioski'"
      >
        Wnioski o konto
        <span v-if="liczbaOczekujacychWnioskow > 0" class="tab-count">
          {{ liczbaOczekujacychWnioskow }}
        </span>
      </button>
    </div>

    <RequestsTableCard
      :rola="user.rola"
      :zapotrzebowania="zapotrzebowania"
      @accept="modalAkceptacji = $event"
      @edit="modalEdycji = $event"
      @reject="modalOdrzucenia = $event"
      @cancel="anulujZapotrzebowanie"
      @change-status="zmienStan"
    />
    <RegistrationRequestsCard
      v-if="user.rola === 'Koordynator' && zakladkaKoordynatora === 'wnioski'"
      :wnioski="wnioskiRejestracji"
      @accept="akceptujWniosek"
      @reject="odrzucWniosek"
    />

    <template v-else>
      <NotificationsCard
        v-if="user.rola === 'Organizacja'"
        :powiadomienia="powiadomienia"
        @mark-read="oznaczPrzeczytane"
        @mark-all-read="oznaczWszystkiePrzeczytane"
      />

      <NewRequestCard
        v-if="user.rola === 'Organizacja'"
        :kategorie="kategorie"
        :podglad-doboru="podgladDoboru"
        @preview="pobierzPodgladDoboru"
        @submit="zlozZapotrzebowanie"
      />

      <DonationIntakeCard
        v-if="user.rola === 'Magazynier'"
        :kategorie="kategorie"
        :produkty="produkty"
        @submit="przyjmijDar"
      />

      <FlowReportCard
        v-if="user.rola === 'Koordynator'"
        :kategorie="kategorie"
      />

      <RequestsTableCard
        :rola="user.rola"
        :zapotrzebowania="zapotrzebowania"
        @accept="modalAkceptacji = $event"
        @edit="modalEdycji = $event"
        @reject="modalOdrzucenia = $event"
        @change-status="zmienStan"
      />

      <UtylizacjeCard
        v-if="user.rola === 'Magazynier'"
        @utylizacja-wykonana="zaladujDane"
      />

      <InventoryCard
        v-if="user.rola === 'Koordynator' || user.rola === 'Magazynier'"
        :produkty="produkty"
      />

      <AccountsManagementCard
        v-if="user.rola === 'Koordynator'"
        :konta="konta"
        v-model:selected-login="wybraneKontoLogin"
        @save="zapiszKonto"
        @create-organization="dodajKontoOrganizacji"
        @delete="usunKonto"
      />
    </template>
  </div>

  <!-- MODALE -->
  <PasswordResetModal
    :open="modalPrzypomnieniaOtwarty"
    :initial-login="poczatkowyLoginDoResetu"
    @close="modalPrzypomnieniaOtwarty = false"
  />

  <CreateAccountModal
    :open="modalRejestracjiOtwarty"
    @close="modalRejestracjiOtwarty = false"
  />

  <AcceptRequestModal
    :zapotrzebowanie="modalAkceptacji"
    :magazynierzy="magazynierzy"
    @close="modalAkceptacji = null"
    @confirm="zatwierdzAkceptacje"
  />

  <EditRequestModal
    :zapotrzebowanie="modalEdycji"
    :kategorie="kategorie"
    @close="modalEdycji = null"
    @save="zapiszEdycje"
  />

  <RejectRequestModal
    :zapotrzebowanie="modalOdrzucenia"
    @close="modalOdrzucenia = null"
    @confirm="zatwierdzOdrzucenie"
  />
</template>
