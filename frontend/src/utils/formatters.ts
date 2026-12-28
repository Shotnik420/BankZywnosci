export function formatujDate(iso: string | null | undefined): string {
  if (!iso) return '—';
  return new Date(iso).toLocaleString('pl-PL', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  });
}

export function formatujDateKrotka(iso: string | null | undefined): string {
  if (!iso) return '—';
  return new Date(iso).toLocaleDateString('pl-PL', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  });
}

export function czyKrotkaData(iso: string | null | undefined): boolean {
  if (!iso) return false;
  const dni = (new Date(iso).getTime() - Date.now()) / (1000 * 60 * 60 * 24);
  return dni <= 10;
}

export function getDzisIso(): string {
  return new Date().toISOString().split('T')[0];
}
