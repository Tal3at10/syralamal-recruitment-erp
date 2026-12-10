import React, { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { customersApi } from '../api/customers';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { ErrorMessage } from '../components/common/ErrorMessage';

export const CreateCustomer: React.FC = () => {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [error, setError] = useState('');
  
  const [formData, setFormData] = useState({
    name: '',
    mobile: '',
    city: '',
  });

  const createMutation = useMutation({
    mutationFn: customersApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['customers'] });
      navigate('/customers');
    },
    onError: (err: any) => {
      setError(err.response?.data?.message || 'فشل في إضافة العميل');
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    createMutation.mutate(formData);
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  return (
    <Layout>
      <div className="create-customer-page">
        <div className="page-header">
          <h1 className="page-title">إضافة عميل جديد</h1>
          <button onClick={() => navigate('/customers')} className="btn btn-outline">
            إلغاء
          </button>
        </div>

        {error && <ErrorMessage message={error} />}

        <Card>
          <form onSubmit={handleSubmit} className="form">
            <div className="form-group">
              <label htmlFor="name">الاسم *</label>
              <input
                type="text"
                id="name"
                name="name"
                value={formData.name}
                onChange={handleChange}
                required
                placeholder="أحمد محمد"
              />
            </div>

            <div className="form-group">
              <label htmlFor="mobile">رقم الجوال *</label>
              <input
                type="tel"
                id="mobile"
                name="mobile"
                value={formData.mobile}
                onChange={handleChange}
                required
                placeholder="05xxxxxxxx"
              />
            </div>

            <div className="form-group">
              <label htmlFor="city">المدينة *</label>
              <input
                type="text"
                id="city"
                name="city"
                value={formData.city}
                onChange={handleChange}
                required
                placeholder="الرياض"
              />
            </div>

            <div className="form-actions">
              <button
                type="submit"
                className="btn btn-primary"
                disabled={createMutation.isPending}
              >
                {createMutation.isPending ? 'جاري الحفظ...' : 'حفظ العميل'}
              </button>
              <button
                type="button"
                onClick={() => navigate('/customers')}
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
