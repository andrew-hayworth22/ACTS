import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { map, Observable } from "rxjs";
import { Person, GetPeopleResponse, GetDutiesResponse } from "./models";

@Injectable({ providedIn: 'root' })
export class PeopleService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/people';

  getPeople(): Observable<Person[]> {
    return this.http
      .get<GetPeopleResponse>(this.baseUrl)
      .pipe(map(response => response.people));
  }

  getDuties(name: string): Observable<GetDutiesResponse> {
    return this.http.get<GetDutiesResponse>(`${this.baseUrl}/${encodeURIComponent(name)}/duties`);
  }
}
