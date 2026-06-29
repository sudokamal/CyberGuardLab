import axios from 'axios';

const API_BASE_URL = 'http://localhost:5023/api';

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request Interceptor to automatically attach Bearer token
apiClient.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response Interceptor to handle unhandled auth issues (e.g. redirect to login)
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      if (window.location.pathname !== '/login' && window.location.pathname !== '/register') {
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

// Interfaces for API payloads and entities
export interface User {
  fullName: string;
  email: string;
  role: string;
}

export interface AuthResponse {
  message: string;
  token: string;
  fullName: string;
  email: string;
  role: string;
}

export interface Asset {
  id: number;
  targetHost: string;
  label: string;
  createdAt: string;
}

export interface ScanJob {
  id: number;
  assetId: number;
  scanType: 'PortScan' | 'NetworkScan' | 'VulnerabilityScan' | 'MalwareScan' | 'PacketAnalysis';
  status: 'Pending' | 'Running' | 'Completed' | 'Failed';
  createdAt: string;
  completedAt?: string;
  resultsSummary?: string;
  asset?: Asset;
}

export interface ScanResult {
  id: number;
  scanJobId: number;
  severity: 'Info' | 'Low' | 'Medium' | 'High' | 'Critical';
  title: string;
  detailsJson: string;
  detectedAt: string;
}

export interface DashboardSummary {
  totalAssets: number;
  totalScansCount: number;
  vulnerabilitySeverityStats: {
    critical: number;
    high: number;
    medium: number;
    low: number;
    info: number;
  };
  recentJobs: Array<{
    id: number;
    scanType: string;
    status: string;
    createdAt: string;
    completedAt?: string;
    resultsSummary?: string;
    targetHost: string;
    label: string;
  }>;
}

// API Services
export const authService = {
  async register(fullName: string, email: string, password: string): Promise<AuthResponse> {
    const { data } = await apiClient.post<AuthResponse>('/auth/register', { fullName, email, password });
    return data;
  },

  async login(email: string, password: string): Promise<AuthResponse> {
    const { data } = await apiClient.post<AuthResponse>('/auth/login', { email, password });
    if (data.token) {
      localStorage.setItem('token', data.token);
      localStorage.setItem('user', JSON.stringify({ fullName: data.fullName, email: data.email, role: data.role }));
    }
    return data;
  },

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  },

  getCurrentUser(): User | null {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
  },

  isAuthenticated(): boolean {
    return !!localStorage.getItem('token');
  }
};

export const assetService = {
  async getAll(): Promise<Asset[]> {
    const { data } = await apiClient.get<Asset[]>('/asset');
    return data;
  },

  async getById(id: number): Promise<Asset> {
    const { data } = await apiClient.get<Asset>(`/asset/${id}`);
    return data;
  },

  async create(targetHost: string, label: string): Promise<Asset> {
    const { data } = await apiClient.post<Asset>('/asset', { targetHost, label });
    return data;
  },

  async update(id: number, targetHost: string, label: string): Promise<Asset> {
    const { data } = await apiClient.put<Asset>(`/asset/${id}`, { targetHost, label });
    return data;
  },

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/asset/${id}`);
  }
};

export const scanJobService = {
  async getAll(): Promise<ScanJob[]> {
    const { data } = await apiClient.get<ScanJob[]>('/scanjobs');
    return data;
  },

  async getById(id: number): Promise<ScanJob> {
    const { data } = await apiClient.get<ScanJob>(`/scanjobs/${id}`);
    return data;
  },

  async getResults(id: number): Promise<ScanResult[]> {
    const { data } = await apiClient.get<ScanResult[]>(`/scanjobs/${id}/results`);
    return data;
  },

  async trigger(assetId: number, scanType: string, additionalConfig?: string): Promise<ScanJob> {
    const { data } = await apiClient.post<ScanJob>('/scanjobs/trigger', {
      assetId,
      scanType,
      additionalConfig: additionalConfig || '',
    });
    return data;
  }
};

export const dashboardService = {
  async getSummary(): Promise<DashboardSummary> {
    const { data } = await apiClient.get<DashboardSummary>('/dashboard/summary');
    return data;
  }
};

export const reportService = {
  async getPdfDownloadUrl(scanJobId: number): Promise<string> {
    // Using Axios to fetch arraybuffer and download to avoid Auth header issues with normal links
    const response = await apiClient.get(`/report/pdf/${scanJobId}`, {
      responseType: 'blob'
    });
    const blob = new Blob([response.data], { type: 'application/pdf' });
    return window.URL.createObjectURL(blob);
  }
};

export interface ScanSchedule {
  id: number;
  assetId: number;
  targetHost: string;
  label: string;
  scanType: 'PortScan' | 'NetworkScan' | 'VulnerabilityScan' | 'MalwareScan' | 'PacketAnalysis';
  scheduleType: 'Once' | 'Daily' | 'Weekly';
  scheduledTime: string;
  intervalMinutes: number;
  isActive: boolean;
  lastRunTime?: string;
  createdAt: string;
  additionalConfig: string;
}

export interface PasswordAnalysisResponse {
  score: number;
  strength: string;
  entropy: number;
  warnings: string[];
  suggestions: string[];
  hasUppercase: boolean;
  hasLowercase: boolean;
  hasDigit: boolean;
  hasSpecialChar: boolean;
  length: number;
}

export const schedulesService = {
  async getAll(assetId?: number): Promise<ScanSchedule[]> {
    const url = assetId ? `/schedules?assetId=${assetId}` : '/schedules';
    const { data } = await apiClient.get<ScanSchedule[]>(url);
    return data;
  },

  async getById(id: number): Promise<ScanSchedule> {
    const { data } = await apiClient.get<ScanSchedule>(`/schedules/${id}`);
    return data;
  },

  async create(assetId: number, scanType: string, scheduleType: string, scheduledTime: string, intervalMinutes: number, additionalConfig?: string): Promise<ScanSchedule> {
    const { data } = await apiClient.post<ScanSchedule>('/schedules', {
      assetId,
      scanType,
      scheduleType,
      scheduledTime,
      intervalMinutes,
      additionalConfig: additionalConfig || ''
    });
    return data;
  },

  async toggle(id: number): Promise<{ id: number; isActive: boolean }> {
    const { data } = await apiClient.put<{ id: number; isActive: boolean }>(`/schedules/${id}/toggle`);
    return data;
  },

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/schedules/${id}`);
  }
};

export const securityService = {
  async analyzePassword(password: string): Promise<PasswordAnalysisResponse> {
    const { data } = await apiClient.post<PasswordAnalysisResponse>('/security/analyze-password', { password });
    return data;
  }
};

// Extend scanJobService with file upload endpoints
export const uploadScanJobService = {
  ...scanJobService,
  
  async uploadPcap(file: File, assetId: number): Promise<ScanJob> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('assetId', assetId.toString());

    const { data } = await apiClient.post<ScanJob>('/scanjobs/upload-pcap', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return data;
  },

  async uploadMalware(file: File, assetId: number): Promise<ScanJob> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('assetId', assetId.toString());

    const { data } = await apiClient.post<ScanJob>('/scanjobs/upload-malware', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return data;
  }
};

