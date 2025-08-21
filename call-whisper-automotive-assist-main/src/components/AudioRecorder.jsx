import React from 'react';
import {
  Card,
  CardContent,
  Typography,
  Button,
  Box,
  Chip,
} from '@mui/material';
import {
  Mic as MicIcon,
  Stop as StopIcon,
  RadioButtonChecked as RecordingIcon
} from '@mui/icons-material';

const AudioRecorder = ({ isRecording, onStartRecording, onStopRecording }) => {
  return (
    <Card>
      <CardContent>
        <Typography variant="h6" gutterBottom>
          Real-Time Audio Recording
        </Typography>

        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2 }}>
          <Button
            variant="contained"
            color="success"
            onClick={onStartRecording}
            disabled={isRecording}
            startIcon={<MicIcon />}
            size="large"
          >
            Start Recording
          </Button>

          <Button
            variant="contained"
            color="error"
            onClick={onStopRecording}
            disabled={!isRecording}
            startIcon={<StopIcon />}
            size="large"
          >
            Stop Recording
          </Button>

          {isRecording && (
            <Chip
              icon={<RecordingIcon />}
              label="Recording..."
              color="error"
              variant="outlined"
              sx={{
                animation: 'pulse 1.5s ease-in-out infinite',
                '@keyframes pulse': {
                  '0%': {
                    opacity: 1,
                  },
                  '50%': {
                    opacity: 0.5,
                  },
                  '100%': {
                    opacity: 1,
                  },
                },
              }}
            />
          )}
        </Box>

        <Typography variant="body2" color="text.secondary">
          {isRecording
            ? 'Recording in progress. Click "Stop Recording" to end the session.'
            : 'Click "Start Recording" to begin real-time transcription.'
          }
        </Typography>
      </CardContent>
    </Card>
  );
};

export default AudioRecorder;
