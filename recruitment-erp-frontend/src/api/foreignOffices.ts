import { apiClient } from './client';
import type { ForeignOffice, CreateForeignOfficeDto, UpdateForeignOfficeDto } from '../types';

export const foreignOfficesApi = {
  getAll: async (): Promise<ForeignOffice[]> => {
    const response = await apiClient.get<ForeignOffice[]>('/foreignoffices');
    return response.data;
  },

  getById: async (id: number): Promise<ForeignOffice> => {
    const response = await apiClient.get<ForeignOffice>(`/foreignoffices/${id}`);
    return response.data;
  },

  create: async (office: CreateForeignOfficeDto): Promise<ForeignOffice> => {
    const response = await apiClient.post<ForeignOffice>('/foreignoffices', office);
    return response.data;
  },

  update: async (id: number, office: UpdateForeignOfficeDto): Promise<ForeignOffice> => {
    const response = await apiClient.put<ForeignOffice>(`/foreignoffices/${id}`, office);
    return response.data;
  },
};
