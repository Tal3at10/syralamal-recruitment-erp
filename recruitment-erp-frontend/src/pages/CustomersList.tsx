import React, { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { Link } from 'react-router-dom';
import { customersApi } from '../api/customers';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';
import { useAuth } from '../context/AuthContext';

export const CustomersList: React.FC = () => {
  const { user } = useAuth();
  const [search, setSearch] = useState('');
  const [debouncedSearch, setDebouncedSearch] = useState('');

  const { data: customers, isLoading, error } = useQuery({
    queryKey: ['customers', debouncedSearch],
    queryFn: () => customersApi.getAll(debouncedSearch || undefined),
  });

  React.useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search);
    }, 500);
    return () => clearTimeout(timer);
  }, [search]);

  if (isLoading) return <Layout><Loading /></Layout>;
  if (error) return <Layout><ErrorMessage message="فشل في تحميل العملاء" /></Layout>;

  return (
    <Layout>
      <div className="customers-page">
        <div className="page-header">
          <h1 className="page-title">العملاء</h1>
          {(user?.role === 'Admin' || user?.role === 'Sales') && (
            <Link to="/customers/create" className="btn btn-primary">
              إضافة عميل جديد
            </Link>
          )}
        </div>

        <Card>
          <div className="search-bar">
            <input
              type="text"
              placeholder="ابحث بالاسم أو رقم الجوال أو المدينة..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="search-input"
            />
          </div>

          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>الاسم</th>
                  <th>رقم الجوال</th>
                  <th>المدينة</th>
                  <th>تاريخ التسجيل</th>
                  <th>الإجراءات</th>
                </tr>
              </thead>
              <tbody>
                {customers?.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="text-center">لا يوجد عملاء</td>
                  </tr>
                ) : (
                  customers?.map((customer) => (
                    <tr key={customer.id}>
                      <td><strong>{customer.name}</strong></td>
                      <td>{customer.mobile}</td>
                      <td>{customer.city}</td>
                      <td>{new Date(customer.registeredAt).toLocaleDateString('ar-EG')}</td>
                      <td>
                        <Link to={`/customers/${customer.id}`} className="btn btn-sm btn-outline">
                          التفاصيل
                        </Link>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </Card>
      </div>
    </Layout>
  );
};
