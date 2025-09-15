export interface Personagem {
  idPersonagem: number;
  nome: string;
  classe: string;
  imagem: string;
  descricao: string;
  ca: number;
  bonusIniciativa: number;
  iniciativa: number;
  hpMaximo: number;
  hpAtual: number;
  isPJ: boolean;
  status: boolean;
  replica: number;
  dataCriacao: Date;
  condicoes: Condicao[];
}

export interface CreatePersonagem {
  nome: string;
  classe: string;
  imagem: string;
  descricao: string;
  ca: number;
  bonusIniciativa: number;
  hpMaximo: number;
  hpAtual: number;
  isPJ: boolean;
}

export interface UpdatePersonagem {
  nome?: string;
  classe?: string;
  imagem?: string;
  descricao?: string;
  ca?: number;
  bonusIniciativa?: number;
  hpMaximo?: number;
  hpAtual?: number;
  status?: boolean;
}

export interface Condicao {
  idCondicao: number;
  duracaoAtual: number;
  valor: number;
  efeito: Efeito;
}

export interface Efeito {
  idEfeito: number;
  filePath: string;
  nome: string;
  duracaoPadrao: number;
  isPositivo: boolean;
  atributoAfetado: string;
  isContinuo: boolean;
}

export interface CreateCondicao {
  efeitoId: number;
  duracao: number;
  valor: number;
}