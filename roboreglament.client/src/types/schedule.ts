
import type {
  CompetitionFormat,
} from '@/types/tournament'

import type { MatchStatus } from '@/types/match'

export interface ScheduleTeam {
  teamId: number
  name: string
}

export interface ScheduleSide {
  number: number
  name: string | null
  teams: ScheduleTeam[]
}

export interface ScheduleMatch {
  matchId: number
  number: number
  name: string | null
  scheduledAt: string | null
  status: MatchStatus
  sides: ScheduleSide[]
}

export interface ScheduleDiscipline {
  disciplineId: number
  name: string
  format: CompetitionFormat
  matches: ScheduleMatch[]
}

export interface TournamentSchedule {
  tournamentId: number
  disciplines: ScheduleDiscipline[]
}
