import React, { useState, useEffect } from 'react';
import { 
  Plus, 
  Trash2, 
  Play, 
  Globe, 
  X, 
  Loader2,
  Edit3,
  Calendar,
  Clock,
  ToggleLeft,
  ToggleRight,
  FileUp
} from 'lucide-react';
import { assetService, scanJobService, schedulesService, uploadScanJobService } from '../services/api';
import type { Asset, ScanSchedule } from '../services/api';

export const Assets: React.FC = () => {
  const [assets, setAssets] = useState<Asset[]>([]);
  const [schedules, setSchedules] = useState<ScanSchedule[]>([]);
  const [loading, setLoading] = useState(true);
  const [schedulesLoading, setSchedulesLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  // Add Asset Modal State
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);
  const [targetHost, setTargetHost] = useState('');
  const [label, setLabel] = useState('');
  const [addLoading, setAddLoading] = useState(false);

  // Trigger Scan Modal State
  const [selectedAsset, setSelectedAsset] = useState<Asset | null>(null);
  const [scanType, setScanType] = useState('PortScan');
  const [additionalConfig, setAdditionalConfig] = useState('');
  const [uploadedFile, setUploadedFile] = useState<File | null>(null);
  const [triggerLoading, setTriggerLoading] = useState(false);

  // Edit Asset Modal State
  const [editingAsset, setEditingAsset] = useState<Asset | null>(null);
  const [editTargetHost, setEditTargetHost] = useState('');
  const [editLabel, setEditLabel] = useState('');
  const [editLoading, setEditLoading] = useState(false);

  // Schedule Scan Modal State
  const [schedulingAsset, setSchedulingAsset] = useState<Asset | null>(null);
  const [schedScanType, setSchedScanType] = useState('PortScan');
  const [schedType, setSchedType] = useState('Daily');
  const [schedTime, setSchedTime] = useState('');
  const [schedInterval, setSchedInterval] = useState(1440); // 1440 minutes = 1 day
  const [schedConfig, setSchedConfig] = useState('');
  const [scheduleLoading, setScheduleLoading] = useState(false);

  const fetchAssets = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await assetService.getAll();
      setAssets(data);
    } catch (err: any) {
      console.error(err);
      setError('Could not retrieve assets from backend node.');
    } finally {
      setLoading(false);
    }
  };

  const fetchSchedules = async () => {
    setSchedulesLoading(true);
    try {
      const data = await schedulesService.getAll();
      setSchedules(data);
    } catch (err) {
      console.error(err);
    } finally {
      setSchedulesLoading(false);
    }
  };

  useEffect(() => {
    fetchAssets();
    fetchSchedules();
  }, []);

  const handleAddAsset = async (e: React.FormEvent) => {
    e.preventDefault();
    setAddLoading(true);
    setError('');
    try {
      await assetService.create(targetHost, label);
      setSuccess('Asset registered successfully!');
      setTargetHost('');
      setLabel('');
      setIsAddModalOpen(false);
      fetchAssets();
      setTimeout(() => setSuccess(''), 3000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create asset. Check host format.');
    } finally {
      setAddLoading(false);
    }
  };

  const handleDeleteAsset = async (id: number) => {
    if (!confirm('Are you sure you want to decommission this asset? All related historical scans and schedules will be lost.')) return;
    setError('');
    try {
      await assetService.delete(id);
      setSuccess('Asset decommissioned.');
      fetchAssets();
      fetchSchedules();
      setTimeout(() => setSuccess(''), 3000);
    } catch (err: any) {
      setError('Failed to delete asset.');
    }
  };

  const handleTriggerScan = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAsset) return;
    setTriggerLoading(true);
    setError('');

    try {
      if (uploadedFile) {
        if (scanType === 'PacketAnalysis') {
          await uploadScanJobService.uploadPcap(uploadedFile, selectedAsset.id);
        } else if (scanType === 'MalwareScan') {
          await uploadScanJobService.uploadMalware(uploadedFile, selectedAsset.id);
        }
        setSuccess(`Uploaded ${uploadedFile.name} and triggered ${scanType}.`);
      } else {
        await scanJobService.trigger(selectedAsset.id, scanType, additionalConfig);
        setSuccess(`Scheduled ${scanType} job for ${selectedAsset.targetHost}.`);
      }
      setSelectedAsset(null);
      setAdditionalConfig('');
      setUploadedFile(null);
      setTimeout(() => setSuccess(''), 4000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to launch scanning pipeline.');
    } finally {
      setTriggerLoading(false);
    }
  };

  const startEditAsset = (asset: Asset) => {
    setEditingAsset(asset);
    setEditTargetHost(asset.targetHost);
    setEditLabel(asset.label);
  };

  const handleEditAsset = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editingAsset) return;
    setEditLoading(true);
    setError('');
    try {
      await assetService.update(editingAsset.id, editTargetHost, editLabel);
      setSuccess('Asset updated successfully!');
      setEditingAsset(null);
      fetchAssets();
      setTimeout(() => setSuccess(''), 3000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to update asset.');
    } finally {
      setEditLoading(false);
    }
  };

  const handleCreateSchedule = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!schedulingAsset) return;
    setScheduleLoading(true);
    setError('');

    // Default time if empty
    const scheduleTimeStr = schedTime ? new Date(schedTime).toISOString() : new Date(Date.now() + 60000).toISOString();

    try {
      await schedulesService.create(
        schedulingAsset.id,
        schedScanType,
        schedType,
        scheduleTimeStr,
        schedInterval,
        schedConfig
      );
      setSuccess(`Created ${schedType} ${schedScanType} schedule for ${schedulingAsset.targetHost}.`);
      setSchedulingAsset(null);
      setSchedConfig('');
      setSchedTime('');
      fetchSchedules();
      setTimeout(() => setSuccess(''), 4000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create scan schedule.');
    } finally {
      setScheduleLoading(false);
    }
  };

  const handleToggleSchedule = async (id: number) => {
    try {
      await schedulesService.toggle(id);
      setSuccess('Schedule status updated.');
      fetchSchedules();
      setTimeout(() => setSuccess(''), 2000);
    } catch (err) {
      setError('Failed to toggle schedule status.');
    }
  };

  const handleDeleteSchedule = async (id: number) => {
    if (!confirm('Are you sure you want to delete this scan schedule?')) return;
    try {
      await schedulesService.delete(id);
      setSuccess('Scan schedule deleted.');
      fetchSchedules();
      setTimeout(() => setSuccess(''), 2500);
    } catch (err) {
      setError('Failed to delete schedule.');
    }
  };

  return (
    <div className="flex-grow bg-slate-950 p-8 overflow-y-auto">
      {/* Top Banner */}
      <div className="flex items-center justify-between mb-8">
        <div>
          <h1 className="text-3xl font-extrabold text-white tracking-tight">Asset Inventory</h1>
          <p className="text-sm text-slate-400 mt-1">Configure, audit, and scan hardware and cloud infrastructure nodes</p>
        </div>
        <button
          onClick={() => setIsAddModalOpen(true)}
          className="flex items-center gap-2 px-4 py-2.5 bg-indigo-600 hover:bg-indigo-500 text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer shadow-lg shadow-indigo-600/10"
        >
          <Plus className="w-4.5 h-4.5" />
          Add Host Asset
        </button>
      </div>

      {/* Notifications */}
      {error && (
        <div className="mb-6 p-4 rounded-lg bg-rose-500/10 border border-rose-500/20 text-rose-400 text-xs">
          {error}
        </div>
      )}

      {success && (
        <div className="mb-6 p-4 rounded-lg bg-emerald-500/10 border border-emerald-500/20 text-emerald-400 text-xs">
          {success}
        </div>
      )}

      {/* Main Assets Table */}
      <div className="space-y-12">
        <div className="bg-slate-900/20 border border-slate-800/80 rounded-xl overflow-hidden shadow-2xl backdrop-blur-sm">
          {loading ? (
            <div className="flex flex-col items-center justify-center py-20 text-slate-500">
              <Loader2 className="w-8 h-8 animate-spin text-indigo-500 mb-4" />
              <p className="text-xs">Fetching active inventory...</p>
            </div>
          ) : assets.length === 0 ? (
            <div className="p-12 text-center text-slate-500 text-sm">
              No network assets currently configured. Get started by adding a host asset.
            </div>
          ) : (
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="bg-slate-900/60 border-b border-slate-800 text-slate-400 text-xs font-bold uppercase tracking-wider">
                  <th className="p-4 pl-6">Host / Target IP</th>
                  <th className="p-4">Label</th>
                  <th className="p-4">Registered At</th>
                  <th className="p-4 text-right pr-6">Operational Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-800/40 text-slate-300 text-sm">
                {assets.map((asset) => (
                  <tr key={asset.id} className="hover:bg-slate-900/40 transition-colors">
                    <td className="p-4 pl-6 font-medium text-white flex items-center gap-3">
                      <Globe className="w-4 h-4 text-indigo-400" />
                      {asset.targetHost}
                    </td>
                    <td className="p-4 text-slate-400">{asset.label}</td>
                    <td className="p-4 text-xs text-slate-500">
                      {new Date(asset.createdAt).toLocaleString()}
                    </td>
                    <td className="p-4 text-right pr-6 space-x-2">
                      <button
                        onClick={() => setSelectedAsset(asset)}
                        className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-indigo-600/10 border border-indigo-500/20 hover:bg-indigo-600 hover:border-indigo-500 text-indigo-400 hover:text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer"
                      >
                        <Play className="w-3.5 h-3.5" />
                        Trigger Scan
                      </button>
                      <button
                        onClick={() => setSchedulingAsset(asset)}
                        className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-violet-600/10 border border-violet-500/20 hover:bg-violet-600 hover:border-violet-500 text-violet-400 hover:text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer"
                      >
                        <Calendar className="w-3.5 h-3.5" />
                        Schedule
                      </button>
                      <button
                        onClick={() => startEditAsset(asset)}
                        className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-emerald-600/10 border border-emerald-500/20 hover:bg-emerald-600 hover:border-emerald-500 text-emerald-400 hover:text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer"
                      >
                        <Edit3 className="w-3.5 h-3.5" />
                        Edit
                      </button>
                      <button
                        onClick={() => handleDeleteAsset(asset.id)}
                        className="inline-flex items-center gap-1.5 px-3 py-1.5 bg-rose-500/10 border border-rose-500/20 hover:bg-rose-600 hover:border-rose-500 text-rose-400 hover:text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer"
                      >
                        <Trash2 className="w-3.5 h-3.5" />
                        Decom
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        {/* Scan Schedules Inventory */}
        <div className="space-y-4">
          <div>
            <h2 className="text-xl font-bold text-white tracking-tight">Active Scan Schedules</h2>
            <p className="text-xs text-slate-400 mt-0.5">Recurring background scanning task orchestrations</p>
          </div>

          <div className="bg-slate-900/20 border border-slate-800/80 rounded-xl overflow-hidden shadow-2xl backdrop-blur-sm">
            {schedulesLoading ? (
              <div className="flex flex-col items-center justify-center py-10 text-slate-500">
                <Loader2 className="w-6 h-6 animate-spin text-indigo-500 mb-2" />
                <p className="text-[10px]">Retrieving schedules...</p>
              </div>
            ) : schedules.length === 0 ? (
              <div className="p-8 text-center text-slate-500 text-xs">
                No active scan schedules configured. Use the Schedule button on any asset above.
              </div>
            ) : (
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="bg-slate-900/60 border-b border-slate-800 text-slate-400 text-xs font-bold uppercase tracking-wider">
                    <th className="p-4 pl-6">Target Host</th>
                    <th className="p-4">Scan Type</th>
                    <th className="p-4">Frequency</th>
                    <th className="p-4">Next Scan (UTC)</th>
                    <th className="p-4">Last Run</th>
                    <th className="p-4 text-center">Status</th>
                    <th className="p-4 text-right pr-6">Actions</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-800/40 text-slate-300 text-sm">
                  {schedules.map((sched) => (
                    <tr key={sched.id} className="hover:bg-slate-900/40 transition-colors">
                      <td className="p-4 pl-6">
                        <span className="font-semibold text-white block">{sched.targetHost}</span>
                        <span className="text-[10px] text-slate-500 block mt-0.5">{sched.label}</span>
                      </td>
                      <td className="p-4">
                        <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-indigo-500/10 border border-indigo-500/20 text-indigo-400">
                          {sched.scanType}
                        </span>
                      </td>
                      <td className="p-4 text-xs text-slate-400">{sched.scheduleType}</td>
                      <td className="p-4 text-xs text-slate-400">
                        {new Date(sched.scheduledTime).toLocaleString()}
                      </td>
                      <td className="p-4 text-xs text-slate-500">
                        {sched.lastRunTime ? new Date(sched.lastRunTime).toLocaleString() : 'Never'}
                      </td>
                      <td className="p-4 text-center">
                        <button
                          onClick={() => handleToggleSchedule(sched.id)}
                          className="inline-flex cursor-pointer text-slate-400 hover:text-white transition-colors"
                        >
                          {sched.isActive ? (
                            <div className="flex items-center gap-1.5 text-emerald-400 text-xs font-semibold">
                              <ToggleRight className="w-6 h-6" />
                              <span>Active</span>
                            </div>
                          ) : (
                            <div className="flex items-center gap-1.5 text-slate-500 text-xs font-semibold">
                              <ToggleLeft className="w-6 h-6" />
                              <span>Disabled</span>
                            </div>
                          )}
                        </button>
                      </td>
                      <td className="p-4 text-right pr-6">
                        <button
                          onClick={() => handleDeleteSchedule(sched.id)}
                          className="p-1.5 text-slate-500 hover:text-rose-400 rounded-lg hover:bg-rose-500/10 border border-transparent hover:border-rose-500/20 transition-all cursor-pointer"
                        >
                          <Trash2 className="w-4 h-4" />
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        </div>
      </div>

      {/* Add Asset Modal */}
      {isAddModalOpen && (
        <div className="fixed inset-0 bg-slate-950/80 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-slate-900 border border-slate-800 rounded-2xl w-full max-w-md p-6 shadow-2xl">
            <div className="flex items-center justify-between pb-4 border-b border-slate-800 mb-6">
              <h3 className="font-bold text-lg text-white">Add Host Asset</h3>
              <button 
                onClick={() => setIsAddModalOpen(false)}
                className="text-slate-400 hover:text-white cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form onSubmit={handleAddAsset} className="space-y-4">
              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Target Host / IP Address
                </label>
                <input
                  type="text"
                  required
                  placeholder="e.g. 192.168.1.100 or scanme.org"
                  value={targetHost}
                  onChange={(e) => setTargetHost(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Descriptive Label
                </label>
                <input
                  type="text"
                  required
                  placeholder="e.g. Primary DB Cluster Server"
                  value={label}
                  onChange={(e) => setLabel(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div className="pt-4 flex justify-end gap-3 border-t border-slate-800">
                <button
                  type="button"
                  onClick={() => setIsAddModalOpen(false)}
                  className="px-4 py-2 rounded-lg bg-slate-950 border border-slate-800 text-slate-400 hover:text-white text-xs font-semibold transition-colors cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={addLoading}
                  className="px-4 py-2 rounded-lg bg-indigo-600 hover:bg-indigo-500 text-white text-xs font-semibold transition-colors cursor-pointer disabled:opacity-50 flex items-center gap-1.5"
                >
                  {addLoading && <Loader2 className="w-3.5 h-3.5 animate-spin" />}
                  Register Asset
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Trigger Scan Modal with File Upload integration */}
      {selectedAsset && (
        <div className="fixed inset-0 bg-slate-950/80 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-slate-900 border border-slate-800 rounded-2xl w-full max-w-md p-6 shadow-2xl">
            <div className="flex items-center justify-between pb-4 border-b border-slate-800 mb-6">
              <div>
                <h3 className="font-bold text-lg text-white">Trigger Audit Pipeline</h3>
                <p className="text-xs text-slate-400 mt-0.5">Target: {selectedAsset.targetHost}</p>
              </div>
              <button 
                onClick={() => {
                  setSelectedAsset(null);
                  setUploadedFile(null);
                  setAdditionalConfig('');
                }}
                className="text-slate-400 hover:text-white cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form onSubmit={handleTriggerScan} className="space-y-4">
              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Scanning Module Type
                </label>
                <select
                  value={scanType}
                  onChange={(e) => {
                    setScanType(e.target.value);
                    setUploadedFile(null);
                    setAdditionalConfig('');
                  }}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                >
                  <option value="PortScan">Port Scanner</option>
                  <option value="NetworkScan">Network Scanner</option>
                  <option value="VulnerabilityScan">Vulnerability Scanner</option>
                  <option value="MalwareScan">Malware File Scanner</option>
                  <option value="PacketAnalysis">Packet Capture Analyzer</option>
                </select>
              </div>

              {/* Dynamic Inputs depending on Scan Type */}
              {scanType === 'NetworkScan' && (
                <div>
                  <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                    Network Subnet Range
                  </label>
                  <input
                    type="text"
                    placeholder="e.g. 192.168.1.0/24 (default)"
                    value={additionalConfig}
                    onChange={(e) => setAdditionalConfig(e.target.value)}
                    className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                  />
                </div>
              )}

              {scanType === 'MalwareScan' && (
                <div className="space-y-3">
                  <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-1">
                    Malware File Source
                  </label>
                  
                  {/* File Upload Box */}
                  <div className="border border-dashed border-slate-800 hover:border-indigo-500/50 rounded-xl p-4 flex flex-col items-center justify-center bg-slate-950/40 transition-colors relative">
                    <input
                      type="file"
                      onChange={(e) => setUploadedFile(e.target.files?.[0] || null)}
                      className="absolute inset-0 opacity-0 cursor-pointer w-full h-full"
                    />
                    <FileUp className="w-8 h-8 text-slate-500 mb-2" />
                    <p className="text-xs text-slate-400 text-center font-medium">
                      {uploadedFile ? uploadedFile.name : "Drag & drop or click to upload file"}
                    </p>
                    <p className="text-[10px] text-slate-600 mt-1">Accepts any file signature for malware checking</p>
                  </div>

                  <div className="text-center text-[10px] text-slate-500 font-semibold uppercase">Or specify server path</div>

                  <input
                    type="text"
                    placeholder="e.g. /var/www/uploads/receipt.pdf"
                    value={additionalConfig}
                    disabled={uploadedFile !== null}
                    onChange={(e) => setAdditionalConfig(e.target.value)}
                    className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all disabled:opacity-40"
                  />
                </div>
              )}

              {scanType === 'PacketAnalysis' && (
                <div className="space-y-3">
                  <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-1">
                    PCAP Capture File
                  </label>
                  
                  {/* File Upload Box */}
                  <div className="border border-dashed border-slate-800 hover:border-indigo-500/50 rounded-xl p-4 flex flex-col items-center justify-center bg-slate-950/40 transition-colors relative">
                    <input
                      type="file"
                      accept=".pcap,.pcapng"
                      onChange={(e) => setUploadedFile(e.target.files?.[0] || null)}
                      className="absolute inset-0 opacity-0 cursor-pointer w-full h-full"
                    />
                    <FileUp className="w-8 h-8 text-slate-500 mb-2" />
                    <p className="text-xs text-slate-400 text-center font-medium">
                      {uploadedFile ? uploadedFile.name : "Upload network capture file (.pcap, .pcapng)"}
                    </p>
                  </div>

                  <div className="text-center text-[10px] text-slate-500 font-semibold uppercase">Or specify server path</div>

                  <input
                    type="text"
                    placeholder="e.g. /var/log/traffic.pcap"
                    value={additionalConfig}
                    disabled={uploadedFile !== null}
                    onChange={(e) => setAdditionalConfig(e.target.value)}
                    className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all disabled:opacity-40"
                  />
                </div>
              )}

              <div className="pt-4 flex justify-end gap-3 border-t border-slate-800">
                <button
                  type="button"
                  onClick={() => {
                    setSelectedAsset(null);
                    setUploadedFile(null);
                    setAdditionalConfig('');
                  }}
                  className="px-4 py-2 rounded-lg bg-slate-950 border border-slate-800 text-slate-400 hover:text-white text-xs font-semibold transition-colors cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={triggerLoading}
                  className="px-4 py-2 rounded-lg bg-indigo-600 hover:bg-indigo-500 text-white text-xs font-semibold transition-colors cursor-pointer disabled:opacity-50 flex items-center gap-1.5"
                >
                  {triggerLoading && <Loader2 className="w-3.5 h-3.5 animate-spin" />}
                  Launch Job
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Edit Asset Modal */}
      {editingAsset && (
        <div className="fixed inset-0 bg-slate-950/80 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-slate-900 border border-slate-800 rounded-2xl w-full max-w-md p-6 shadow-2xl">
            <div className="flex items-center justify-between pb-4 border-b border-slate-800 mb-6">
              <h3 className="font-bold text-lg text-white">Edit Host Asset</h3>
              <button 
                onClick={() => setEditingAsset(null)}
                className="text-slate-400 hover:text-white cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form onSubmit={handleEditAsset} className="space-y-4">
              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Target Host / IP Address
                </label>
                <input
                  type="text"
                  required
                  placeholder="e.g. 192.168.1.100 or scanme.org"
                  value={editTargetHost}
                  onChange={(e) => setEditTargetHost(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Descriptive Label
                </label>
                <input
                  type="text"
                  required
                  placeholder="e.g. Primary DB Cluster Server"
                  value={editLabel}
                  onChange={(e) => setEditLabel(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div className="pt-4 flex justify-end gap-3 border-t border-slate-800">
                <button
                  type="button"
                  onClick={() => setEditingAsset(null)}
                  className="px-4 py-2 rounded-lg bg-slate-950 border border-slate-800 text-slate-400 hover:text-white text-xs font-semibold transition-colors cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={editLoading}
                  className="px-4 py-2 rounded-lg bg-indigo-600 hover:bg-indigo-500 text-white text-xs font-semibold transition-colors cursor-pointer disabled:opacity-50 flex items-center gap-1.5"
                >
                  {editLoading && <Loader2 className="w-3.5 h-3.5 animate-spin" />}
                  Save Changes
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Schedule Scan Modal */}
      {schedulingAsset && (
        <div className="fixed inset-0 bg-slate-950/80 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-slate-900 border border-slate-800 rounded-2xl w-full max-w-md p-6 shadow-2xl">
            <div className="flex items-center justify-between pb-4 border-b border-slate-800 mb-6">
              <div>
                <h3 className="font-bold text-lg text-white">Create Scan Schedule</h3>
                <p className="text-xs text-slate-400 mt-0.5">Asset: {schedulingAsset.targetHost}</p>
              </div>
              <button 
                onClick={() => setSchedulingAsset(null)}
                className="text-slate-400 hover:text-white cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form onSubmit={handleCreateSchedule} className="space-y-4">
              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Module Type
                </label>
                <select
                  value={schedScanType}
                  onChange={(e) => setSchedScanType(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                >
                  <option value="PortScan">Port Scanner</option>
                  <option value="NetworkScan">Network Scanner</option>
                  <option value="VulnerabilityScan">Vulnerability Scanner</option>
                  <option value="MalwareScan">Malware File Scanner</option>
                  <option value="PacketAnalysis">Packet Capture Analyzer</option>
                </select>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                    Frequency
                  </label>
                  <select
                    value={schedType}
                    onChange={(e) => {
                      setSchedType(e.target.value);
                      if (e.target.value === 'Once') setSchedInterval(0);
                      else if (e.target.value === 'Daily') setSchedInterval(1440);
                      else if (e.target.value === 'Weekly') setSchedInterval(10080);
                    }}
                    className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                  >
                    <option value="Once">Once</option>
                    <option value="Daily">Daily</option>
                    <option value="Weekly">Weekly</option>
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                    Interval (Minutes)
                  </label>
                  <input
                    type="number"
                    required
                    disabled={schedType === 'Once'}
                    value={schedInterval}
                    onChange={(e) => setSchedInterval(parseInt(e.target.value) || 0)}
                    className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all disabled:opacity-40"
                  />
                </div>
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2 flex items-center gap-1">
                  <Clock className="w-3.5 h-3.5 text-indigo-400" />
                  First Run Start Time (Local)
                </label>
                <input
                  type="datetime-local"
                  required
                  value={schedTime}
                  onChange={(e) => setSchedTime(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">
                  Additional Configuration / Target
                </label>
                <input
                  type="text"
                  placeholder="e.g. Subnet, custom file path, etc."
                  value={schedConfig}
                  onChange={(e) => setSchedConfig(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-lg bg-slate-950 border border-slate-800 focus:border-indigo-500 focus:ring-1 focus:ring-indigo-500 outline-none text-slate-200 text-sm transition-all"
                />
              </div>

              <div className="pt-4 flex justify-end gap-3 border-t border-slate-800">
                <button
                  type="button"
                  onClick={() => setSchedulingAsset(null)}
                  className="px-4 py-2 rounded-lg bg-slate-950 border border-slate-800 text-slate-400 hover:text-white text-xs font-semibold transition-colors cursor-pointer"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={scheduleLoading}
                  className="px-4 py-2 rounded-lg bg-indigo-600 hover:bg-indigo-500 text-white text-xs font-semibold transition-colors cursor-pointer disabled:opacity-50 flex items-center gap-1.5"
                >
                  {scheduleLoading && <Loader2 className="w-3.5 h-3.5 animate-spin" />}
                  Schedule Scan
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};
