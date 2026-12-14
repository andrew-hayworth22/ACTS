export interface Person {
  personId: number;
  name: string;
  currentRank: string;
  currentDutyTitle: string;
  careerStartDate: string | null;
  careerEndDate: string| null;
}

export interface GetPeopleResponse {
  people: Person[];
}
