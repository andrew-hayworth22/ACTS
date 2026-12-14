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
export interface AstronautDuty {
  id: number;
  rank: string;
  title: string;
  startDate: string;
  endDate: string | null;
}

export interface GetDutiesResponse {
  person: Person;
  astronautDuties: AstronautDuty[];
}
