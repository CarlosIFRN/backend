import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import { ViaCepResponse } from './via-cep.model';

@Injectable({ providedIn: 'root' })
export class ViaCepService {
  constructor(private readonly http: HttpClient) {}

  consultar(cep: string): Observable<ViaCepResponse> {
    const cepLimpo = cep.replace(/\D/g, '');
    return this.http
      .get<ViaCepResponse>(`https://viacep.com.br/ws/${cepLimpo}/json/`)
      .pipe(map((response) => response));
  }
}
