import { Personagem } from './personagem.model';

export interface Combate {
  idCombate: number;
  nome: string;
  personagens: Personagem[];
  rodadaAtual: number;
  turnoAtual: number;
  ultimoDaRodada?: Personagem;
  dataInicio: Date;
  dataFim?: Date;
  ativo: boolean;
  personagemAtual?: Personagem;
}

export interface CreateCombate {
  nome: string;
  personagemIds: number[];
}

export interface UpdateCombate {
  nome?: string;
  ativo?: boolean;
}