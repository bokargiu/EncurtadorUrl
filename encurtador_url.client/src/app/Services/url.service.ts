import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class UrlService {

  constructor(private http: HttpClient) { }

  public post(url: string): Observable<any> {
    return this.http.post(`${API_URL}/Url`, {
      url: url,
      domain: window.location.origin + '/encurtador'
    });
  }

  public get(code: string): Observable<any> {
    return this.http.get(`${API_URL}/Url/${code}`);
  }

  public getAll(): Observable<{ originalUrl: string; code: string }[]> {
    return this.http.get<{ originalUrl: string; code: string }[]>(`${API_URL}/Url`);
  }

  public delete(code: string): Observable<void> {
    return this.http.delete<void>(`${API_URL}/Url/${code}`);
  }

  public status(): Observable<{ count: number; limitReached: boolean }> {
    return this.http.get<{ count: number; limitReached: boolean }>(`${API_URL}/Url/status`);
  }
}
