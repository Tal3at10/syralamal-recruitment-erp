import React, { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { ordersApi } from '../api/orders';
import { customersApi } from '../api/customers';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { ErrorMessage } from '../components/common/ErrorMessage';
import { useAuth } from '../context/AuthContext';

export const CreateOrder: React.FC = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { user } = useAuth();
  const [error, setError] = useState('');
  
  const [formData, setFormData] = useState({
    customerId: 0,
    nationality: '',
    occupation: '',
    assignedUserId: user?.userId || 0,
    foreignOfficeId: undefined as number | undefined,
    notes: '',
  });

  const { data: customers } = useQuery({
    queryKey: ['customers'],
    queryFn: () => customersApi.getAll(),
  });

  const createMutation = useMutation({
    mutationFn: ordersApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['orders'] });
      navigate('/orders');
    },
    onError: (err: any) => {
      setError(err.response?.data?.message || 'فشل في إنشاء الطلب');
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    createMutation.mutate(formData);
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData({
      ...formData,
      [name]: name === 'customerId' || name === 'assignedUserId' || name === 'foreignOfficeId' 
        ? (value ? Number(value) : undefined) 
        : value,
    });
  };

  return (
    <Layout>
      <div className="create-order-page">
        <div className="page-header">
          <h1 className="page-title">إنشاء طلب جديد</h1>
          <button onClick={() => navigate('/orders')} className="btn btn-outline">
            إلغاء
          </button>
        </div>

        {error && <ErrorMessage message={error} />}

        <Card>
          <form onSubmit={handleSubmit} className="form">
            <div className="form-group">
              <label htmlFor="customerId">العميل *</label>
              <select
                id="customerId"
                name="customerId"
                value={formData.customerId}
                onChange={handleChange}
                required
              >
                <option value={0}>اختر العميل...</option>
                {customers?.map((customer) => (
                  <option key={customer.id} value={customer.id}>
                    {customer.name} - {customer.mobile}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="nationality">الجنسية *</label>
              <select
                id="nationality"
                name="nationality"
                value={formData.nationality}
                onChange={handleChange}
                required
              >
                <option value="">اختر الجنسية...</option>
                <option value="إثيوبيا">إثيوبيا</option>
                <option value="الفلبين">الفلبين</option>
                <option value="كينيا">كينيا</option>
                <option value="أوغندا">أوغندا</option>
                <option value="بنغلاديش">بنغلاديش</option>
                <option value="سريلانكا">سريلانكا</option>
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="occupation">المهنة *</label>
              <select
                id="occupation"
                name="occupation"
                value={formData.occupation}
                onChange={handleChange}
                required
              >
                <option value="">اختر المهنة...</option>
                <option value="عاملة منزلية">عاملة منزلية</option>
                <option value="سائق خاص">سائق خاص</option>
                <option value="طباخ">طباخ</option>
                <option value="مربية أطفال">مربية أطفال</option>
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="notes">ملاحظات</label>
              <textarea
                id="notes"
                name="notes"
                value={formData.notes}
                onChange={handleChange}
                rows={3}
                placeholder="أي ملاحظات إضافية..."
              />
            </div>

            <div className="form-actions">
              <button
                type="submit"
                className="btn btn-primary"
                disabled={createMutation.isPending}
              >
                {createMutation.isPending ? 'جاري الإنشاء...' : 'إنشاء الطلب'}
              </button>
              <button
                type="button"
                onClick={() => navigate('/orders')}
                className="btn btn-outline"
              >
                إلغاء
              </button>
            </div>
          </form>
        </Card>
      </div>
    </Layout>
  );
};
