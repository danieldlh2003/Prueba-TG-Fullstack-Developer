import { WindowMovement } from '../../core/models/production.model';

const actionLabels: Record<string, string> = {
  WindowCreated: 'Ventana creada',
  StationStarted: 'Inicio de estación',
  StationCompleted: 'Estación completada'
};

export function getMovementActionLabel(row: WindowMovement): string {
  return actionLabels[row.actionCode] ?? row.actionCode;
}

export function getMovementRouteLabel(row: WindowMovement): string {
  const from = row.fromStationCode ?? '—';
  const to = row.toStationCode ?? '—';

  if (row.actionCode === 'StationStarted' && row.fromStationCode && row.toStationCode) {
    return `${from} → ${to}`;
  }
  if (row.actionCode === 'StationCompleted' && row.fromStationCode && row.toStationCode) {
    return `${from} → ${to}`;
  }
  if (row.actionCode === 'StationCompleted' && row.fromStationCode && !row.toStationCode) {
    return `${from} → Fin de producción`;
  }
  if (row.actionCode === 'WindowCreated') {
    return 'Alta en lote';
  }
  return `${from} → ${to}`;
}
