export interface Endereco {
  cep: string;
  logradouro: string;
  numero: string;
  bairro: string;
  cidade: string;
  uf: string;
}

export interface Tutor {
  id?: number;
  nome: string;
  telefone?: string | null;
  endereco: Endereco;
}

export interface Animal {
  id: number;
  nome: string;
  idade: number | null;
  peso: number;
  dataNascimento: string;
  especie: string;
  foto: string | null;
  tutor: Tutor;
}

export interface AnimalUpsert {
  nome: string;
  idade: number | null;
  peso: number;
  dataNascimento: string;
  especie: string;
  foto?: string | null;
  tutor: Tutor;
}
