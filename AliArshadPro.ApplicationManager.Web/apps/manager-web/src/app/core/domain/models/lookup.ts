export class Lookup {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;

  constructor() {
    this.id = '';
    this.name = '';
    this.isActive = true;
  }
}

export class LookupWithCode extends Lookup {
  code: string;

  constructor() {
    super();
    this.code = '';
  }
}