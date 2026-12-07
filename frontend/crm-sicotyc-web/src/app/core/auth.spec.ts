import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors, HttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService, Session } from './services/auth.service';
import { authInterceptor } from './auth';

describe('Sesión y solicitudes autenticadas', () => {
  let auth: AuthService;
  let http: HttpClient;
  let requests: HttpTestingController;
  const session: Session = {
    userId: 'user', companyId: 'company', email: 'user@example.test',
    firstName: 'Usuario', lastName: null, roles: ['Operations'],
    accessToken: 'test-token', expiresAt: new Date(Date.now() + 60000).toISOString(),
  };

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [
      { provide: Router, useValue: { navigateByUrl: () => Promise.resolve(true) } },
      provideHttpClient(withInterceptors([authInterceptor])),
      provideHttpClientTesting(),
    ] });
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpClient);
    requests = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { requests.verify(); sessionStorage.clear(); });

  it('envía las credenciales y agrega el JWT solo a la API', () => {
    auth.login(session.email, 'password').subscribe();
    const login = requests.expectOne('/api/auth/login');
    expect(login.request.body).toEqual({ email: session.email, password: 'password' });
    expect(login.request.headers.has('Authorization')).toBe(false);
    login.flush(session);
    auth.me().subscribe();
    const me = requests.expectOne('/api/auth/me');
    expect(me.request.headers.get('Authorization')).toBe('Bearer test-token');
    me.flush({ ...session, firstName: 'Actualizado' });
    expect(auth.session()?.firstName).toBe('Actualizado');
    http.get('https://example.test/data').subscribe();
    const external = requests.expectOne('https://example.test/data');
    expect(external.request.headers.has('Authorization')).toBe(false);
    external.flush({});
  });

  it('descarta una sesión vencida', () => {
    auth.session.set({ ...session, expiresAt: '2000-01-01T00:00:00Z' });
    expect(auth.token()).toBeNull();
    expect(auth.session()).toBeNull();
  });

  it('borra la sesión al recibir 401 desde una solicitud autenticada', () => {
    auth.session.set(session);
    http.get('/api/users').subscribe({ error: () => {} });
    requests.expectOne('/api/users').flush({}, { status: 401, statusText: 'Unauthorized' });
    expect(auth.session()).toBeNull();
  });
});
