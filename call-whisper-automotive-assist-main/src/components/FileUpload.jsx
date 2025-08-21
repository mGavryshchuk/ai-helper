import React, { useState } from 'react';
import {
  Card,
  CardContent,
  Typography,
  Button,
  Box,
  Input,
  Chip,
  Alert,
} from '@mui/material';
import { CloudUpload as CloudUploadIcon } from '@mui/icons-material';
import axios from 'axios';

const FileUpload = ({ onTranscriptionsUpdate, apiUrl }) => {
  const [selectedFile, setSelectedFile] = useState(null);
  const [uploading, setUploading] = useState(false);
  const [uploadStatus, setUploadStatus] = useState(null);

  const onFileChange = (event) => {
    setSelectedFile(event.target.files[0]);
    setUploadStatus(null);
  };

  const onFileUpload = async () => {
    if (!selectedFile) {
      setUploadStatus({ type: 'error', message: 'Please select a file first' });
      return;
    }

    setUploading(true);
    setUploadStatus(null);

    const formData = new FormData();
    formData.append('myFile', selectedFile, selectedFile.name);

    try {
      const url = `http://${apiUrl}/api/uploadfile`;
      console.log('API CALL:', url);

      const response = await axios.post(url, formData);
      console.log('Response from server:', response.data);

      onTranscriptionsUpdate(response.data);
      setUploadStatus({ type: 'success', message: 'File uploaded successfully!' });
    } catch (error) {
      console.error('Error uploading file:', error);
      setUploadStatus({
        type: 'error',
        message: 'An error occurred while uploading the file.'
      });
    } finally {
      setUploading(false);
    }
  };

  return (
    <Card>
      <CardContent>
        <Typography variant="h6" gutterBottom>
          Upload Audio File
        </Typography>

        <Box sx={{ mb: 2 }}>
          <Input
            type="file"
            onChange={onFileChange}
            inputProps={{ accept: '.wav,.mp3,.m4a,.ogg' }}
            sx={{ mb: 2 }}
          />

          <Button
            variant="contained"
            onClick={onFileUpload}
            disabled={!selectedFile || uploading}
            startIcon={<CloudUploadIcon />}
            sx={{ ml: 1 }}
          >
            {uploading ? 'Uploading...' : 'Upload'}
          </Button>
        </Box>

        {selectedFile && (
          <Box sx={{ mb: 2 }}>
            <Typography variant="subtitle2" gutterBottom>
              File Details:
            </Typography>
            <Chip label={`Name: ${selectedFile.name}`} sx={{ mr: 1, mb: 1 }} />
            <Chip label={`Type: ${selectedFile.type}`} sx={{ mr: 1, mb: 1 }} />
            <Chip
              label={`Modified: ${selectedFile.lastModifiedDate?.toDateString()}`}
              sx={{ mr: 1, mb: 1 }}
            />
          </Box>
        )}

        {uploadStatus && (
          <Alert severity={uploadStatus.type} sx={{ mt: 2 }}>
            {uploadStatus.message}
          </Alert>
        )}

        {!selectedFile && (
          <Typography variant="body2" color="text.secondary">
            Choose an audio file before pressing the Upload button
          </Typography>
        )}
      </CardContent>
    </Card>
  );
};

export default FileUpload;
