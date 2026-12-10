import React, { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { foreignOfficesApi } from '../api/foreignOffices';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';
import { useAuth } from '../context/AuthContext';
import type { ForeignOffice } from '../types';

const emptyForm = { name: '', country: '', contactInfo: '' };

export const ForeignOffices: React.FC = () => {
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [selected, setSelected] = useState<ForeignOffice | null>(null);
  const [error, setError] = useState('');

  const { data: offices, isLoading } = useQuery({
    queryKey: ['foreign-offices'],
    queryFn: foreignOfficesApi.getAll,
  });

  const saveMutation = useMutation({
    mutationFn: async () => {
      if (editingId) {
        return foreignOfficesApi.update(editingId, form);
      }
      return foreignOfficesApi.create(form);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['foreign-offices'] });
      setForm(emptyForm);
      setEditingId(null);
      setError('');
    },
    onError: (e: any) => setError(e.response?.data?.message || 'فشل الحفظ'),
  });

  const startEdit = (office: ForeignOffice) => {
    setEditingId(office.id);
    setForm({ name: office.name, country: office.country, contactInfo: office.contactInfo });
    setError('');
  };

  const viewOrders = async (office: ForeignOffice) => {
    const detail = await foreignOfficesApi.getById(office.id);
    setSelected(detail);
  };

  if (isLoading) return <Layout><Loading /></Layout>;

  const isAdmin = user?.role === 'Admin';

  return (
    <Layout>
      <div className="page-header">
        <h1 className="page-title">المكاتب الخارجية</h1>
      </div>

      {error && <ErrorMessage message={error} />}

      {isAdmin && (
        <Card>
          <div className="card-body">
            <h3>{editingId ? 'تعديل مكتب' : 'إضافة مكتب'}</h3>
            <form
              className="form"
              onSubmit={(e) => { e.preventDefault(); saveMutation.mutate(); }}
            >
              <div className="info-grid">
                <div className="form-group">
                  <label>اسم المكتب</label>
                  <input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
                </div>
                <div className="form-group">
                  <label>الدولة</label>
                  <input value={form.country} onChange={(e) => setForm({ ...form, country: e.target.value })} required />
                </div>
              </div>
              <div className="form-group">
                <label>معلومات التواصل</label>
                <input value={form.contactInfo} onChange={(e) => setForm({ ...form, contactInfo: e.target.value })} />
              </div>
              <div className="form-actions">
                <button className="btn btn-primary" disabled={saveMutation.isPending}>
                  {saveMutation.isPending ? 'جاري الحفظ...' : editingId ? 'حفظ التعديل' : 'إضافة'}
                </button>
                {editingId && (
                  <button type="button" className="btn btn-outline" onClick={() => { setEditingId(null); setForm(emptyForm); }}>
                    إلغاء
                  </button>
                )}
              </div>
            </form>
          </div>
        </Card>
      )}

      <Card>
        <div className="table-container">
          <table className="data-table">
            <thead>
              <tr>
                <th>اسم المكتب</th>
                <th>الدولة</th>
                <th>التواصل</th>
                <th>عدد الطلبات</th>
                <th>الإجراءات</th>
              </tr>
            </thead>
            <tbody>
              {offices?.length === 0 ? (
                <tr><td colSpan={5} className="text-center">لا توجد مكاتب</td></tr>
              ) : offices?.map((office) => (
                <tr key={office.id}>
                  <td><strong>{office.name}</strong></td>
                  <td>{office.country}</td>
                  <td>{office.contactInfo || '-'}</td>
                  <td>{office.ordersCount}</td>
                  <td>
                    <button className="btn btn-sm btn-outline" onClick={() => viewOrders(office)}>الطلبات</button>
                    {isAdmin && <button className="btn btn-sm btn-outline" onClick={() => startEdit(office)}>تعديل</button>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Card>

      {selected && (
        <Card>
          <div className="card-header">
            <h3>طلبات {selected.name}</h3>
          </div>
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>رقم الطلب</th>
                  <th>العميل</th>
                  <th>الجنسية</th>
                  <th>المهنة</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {selected.orders.length === 0 ? (
                  <tr><td colSpan={5} className="text-center">لا توجد طلبات</td></tr>
                ) : selected.orders.map((order) => (
                  <tr key={order.id}>
                    <td>{order.orderNumber}</td>
                    <td>{order.customerName}</td>
                    <td>{order.nationality}</td>
                    <td>{order.occupation}</td>
                    <td><span className={`status-badge status-${order.status}`}>{order.statusText}</span></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </Card>
      )}
    </Layout>
  );
};
