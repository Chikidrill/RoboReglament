
import { apiRequest } from '@/api/http'
import type {
  TournamentSchedule,
} from '@/types/schedule'

export function getTournamentSchedule(
  tournamentId: number,
  signal?: AbortSignal,
): Promise<TournamentSchedule> {
  return apiRequest<TournamentSchedule>(
    `/api/tournaments/${tournamentId}/schedule`,
    { signal },
  )
}
