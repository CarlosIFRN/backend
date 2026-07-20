import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Animal, AnimalUpsert } from '../models/animal.model';

@Injectable({ providedIn: 'root' })
export class AnimaisService {
  private readonly baseUrl = `${environment.apiUrl}/animais`;

  constructor(private readonly http: HttpClient) {}

  listar(busca?: string): Observable<Animal[]> {
    const params = busca ? new HttpParams().set('busca', busca) : undefined;
    return this.http.get<Animal[]>(this.baseUrl, { params });
  }

  buscarPorId(id: number): Observable<Animal> {
    return this.http.get<Animal>(`${this.baseUrl}/${id}`);
  }

  criar(animal: AnimalUpsert): Observable<Animal> {
    return this.http.post<Animal>(this.baseUrl, animal);
  }

  atualizar(id: number, animal: AnimalUpsert): Observable<Animal> {
    return this.http.put<Animal>(`${this.baseUrl}/${id}`, animal);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
