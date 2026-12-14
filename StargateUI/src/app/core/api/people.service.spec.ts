import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PeopleService } from './people.service';

describe('PeopleService', () => {
  let service: PeopleService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(PeopleService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('unwraps the people array from the response', () => {
    let result: unknown;
    service.getPeople().subscribe(people => (result = people));

    const request = http.expectOne('/api/v1/people');
    expect(request.request.method).toBe('GET');
    request.flush({ people: [{ personId: 1, name: 'Jane Doe' }] });

    expect(result).toEqual([{ personId: 1, name: 'Jane Doe' }]);
  });
});
